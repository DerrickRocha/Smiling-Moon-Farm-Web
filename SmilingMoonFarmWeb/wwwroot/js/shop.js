(() => {
    const products = document.getElementById("shop-products");
    const loadMore = document.getElementById("shop-load-more");
    const status = document.getElementById("shop-loading-status");
    if (!products || !loadMore || !status) return;

    let loading = false;
    let observer;

    async function loadNextPage() {
        if (loading || loadMore.hidden) return;
        loading = true;
        observer?.unobserve(loadMore);
        status.textContent = "Loading products…";
        loadMore.setAttribute("aria-busy", "true");

        try {
            const page = Number(loadMore.dataset.nextPage);
            const url = new URL(products.dataset.productsUrl, window.location.href);
            url.searchParams.set("page", page);
            url.searchParams.set("pageSize", products.dataset.pageSize);
            const response = await fetch(url);
            if (!response.ok) throw new Error("Unable to load products");
            const hasMore = response.headers.get("X-Has-More");
            if (hasMore !== "true" && hasMore !== "false") throw new Error("Invalid response");
            const html = await response.text();
            products.insertAdjacentHTML("beforeend", html);

            if (hasMore === "true") {
                loadMore.dataset.nextPage = String(page + 1);
                const nextUrl = new URL(loadMore.href);
                nextUrl.searchParams.set("page", page + 1);
                loadMore.href = nextUrl.toString();
                status.textContent = "";
                observer?.observe(loadMore);
            } else {
                loadMore.hidden = true;
                status.textContent = "All products loaded.";
            }
        } catch (error) {
            status.textContent = "Could not load products. Select Load more products to retry.";
        } finally {
            loading = false;
            loadMore.removeAttribute("aria-busy");
        }
    }

    loadMore.addEventListener("click", event => {
        event.preventDefault();
        loadNextPage();
    });

    if ("IntersectionObserver" in window) {
        observer = new IntersectionObserver(entries => {
            if (entries.some(entry => entry.isIntersecting)) loadNextPage();
        }, { rootMargin: "200px" });
        observer.observe(loadMore);
    }
})();
