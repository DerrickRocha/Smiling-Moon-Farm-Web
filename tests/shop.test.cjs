const test = require("node:test");
const assert = require("node:assert/strict");
const fs = require("node:fs");
const vm = require("node:vm");
const path = require("node:path");

const script = fs.readFileSync(path.join(__dirname, "../SmilingMoonFarmWeb/wwwroot/js/shop.js"), "utf8");
const tick = () => new Promise(resolve => setImmediate(resolve));

function setup(withObserver = true) {
    const requests = [];
    const products = {
        dataset: { productsUrl: "/Shop/Products", pageSize: "2" },
        html: "",
        insertAdjacentHTML(position, html) { assert.equal(position, "beforeend"); this.html += html; }
    };
    const link = {
        dataset: { nextPage: "2" }, href: "http://example.test/Shop?page=2&pageSize=2",
        hidden: false, attributes: {},
        addEventListener(name, callback) { this[name] = callback; },
        setAttribute(name, value) { this.attributes[name] = value; },
        removeAttribute(name) { delete this.attributes[name]; }
    };
    const status = { textContent: "" };
    let observer;
    class Observer {
        constructor(callback) { this.callback = callback; this.observed = false; observer = this; }
        observe() { this.observed = true; }
        unobserve() { this.observed = false; }
        intersect() { this.callback([{ isIntersecting: true }]); }
    }
    const elements = { "shop-products": products, "shop-load-more": link, "shop-loading-status": status };
    const context = {
        document: { getElementById: id => elements[id] },
        window: { location: { href: "http://example.test/Shop" } },
        URL,
        fetch: url => new Promise((resolve, reject) => requests.push({ url, resolve, reject }))
    };
    if (withObserver) { context.window.IntersectionObserver = Observer; context.IntersectionObserver = Observer; }
    vm.runInNewContext(script, context);
    return { products, link, status, requests, observer };
}

function response(html, more) {
    return { ok: true, headers: { get: () => more }, text: async () => html };
}

test("scroll appends pages once and stops at the last page", async () => {
    const { products, link, status, requests, observer } = setup();
    observer.intersect();
    observer.intersect();
    assert.equal(requests.length, 1);
    assert.equal(requests[0].url.searchParams.get("page"), "2");
    assert.equal(requests[0].url.searchParams.get("pageSize"), "2");
    requests[0].resolve(response("<div>two</div>", "true"));
    await tick();
    assert.equal(products.html, "<div>two</div>");
    assert.equal(link.dataset.nextPage, "3");
    assert.equal(new URL(link.href).searchParams.get("page"), "3");
    assert.equal(observer.observed, true);
    observer.intersect();
    requests[1].resolve(response("<div>three</div>", "false"));
    await tick();
    assert.equal(products.html, "<div>two</div><div>three</div>");
    assert.equal(link.hidden, true);
    assert.equal(observer.observed, false);
    assert.equal(status.textContent, "All products loaded.");
    observer.intersect();
    assert.equal(requests.length, 2);
});

test("failed loads stop automatic requests and allow retry of the same page", async () => {
    const { products, link, status, requests, observer } = setup();
    observer.intersect();
    requests[0].resolve({ ok: false });
    await tick();
    assert.match(status.textContent, /retry/);
    assert.equal(observer.observed, false);
    assert.equal(link.dataset.nextPage, "2");
    let prevented = false;
    link.click({ preventDefault() { prevented = true; } });
    assert.equal(prevented, true);
    assert.equal(requests[1].url.searchParams.get("page"), "2");
    requests[1].resolve(response("<div>retry</div>", "true"));
    await tick();
    assert.equal(products.html, "<div>retry</div>");
    assert.equal(observer.observed, true);
});

test("manual loading works without IntersectionObserver", async () => {
    const { link, products, requests } = setup(false);
    link.click({ preventDefault() {} });
    requests[0].resolve(response("<div>manual</div>", "false"));
    await tick();
    assert.equal(products.html, "<div>manual</div>");
    assert.equal(link.hidden, true);
});
