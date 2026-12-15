// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener("DOMContentLoaded", () => {
    const mobileMenu = document.getElementById("mobileMenu")
    const mobileMenuLinks = document.getElementById("mobileMenuLinks");
    if (!mobileMenuLinks || !mobileMenu)
        return;
    
    const setOpen = (open) => {
        mobileMenuLinks.classList.toggle("active", open)
    };
    
    mobileMenu.addEventListener("click", () => {
        setOpen(!mobileMenuLinks.classList.contains("active"))
    });
    
    // clicking outside
    document.addEventListener("click", (event) => {
        if (!mobileMenu.contains(event.target) && !mobileMenuLinks.contains(event.target)) {
            setOpen(false)
        }
    });

    document.addEventListener("keydown", (event) => {
        if (event.key === "Escape" && links.classList.contains("active")) {
            setOpen(false);
            mobileMenu.focus();
        }
    });
  
});
