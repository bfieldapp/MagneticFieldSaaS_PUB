(function () {
    "use strict";

    function isStepsField(el) {
        // Razor asp-for обычно даёт name вида "Input.Steps"
        const name = (el.getAttribute("name") || "").toLowerCase();
        const id = (el.getAttribute("id") || "").toLowerCase();

        return name.endsWith(".steps") || name === "steps" || id.endsWith("_steps") || id.endsWith("steps");
    }

    function setZeroLike(el) {
        const tag = el.tagName.toLowerCase();
        const type = (el.getAttribute("type") || "").toLowerCase();

        // 🔹 explicit default has top priority
        const def = el.getAttribute("data-mf-default");
        if (def !== null) {
            el.value = def;
            return;
        }

        if (tag === "input") {
            if (type === "number") {

                // ✅ Special case: Steps should reset to its default
                if (isStepsField(el)) {
                    // If markup had a value="..." it becomes el.defaultValue
                    if (el.defaultValue && el.defaultValue.trim() !== "") {
                        el.value = el.defaultValue;
                        return;
                    }

                    // fallback default (if nothing specified)
                    el.value = "2000";
                    return;
                }

                // Default behavior for all other number inputs
                el.value = "0";

            } else if (type === "checkbox" || type === "radio") {
                el.checked = false;
            } else if (
                type === "text" ||
                type === "email" ||
                type === "search" ||
                type === "tel" ||
                type === "url"
            ) {
                el.value = "0";
            } else if (type === "hidden") {
                // do nothing (antiforgery, internal state)
            } else {
                el.value = "";
            }
        }
        else if (tag === "textarea") {
            el.value = "";
        }
        else if (tag === "select") {
            el.selectedIndex = 0;
        }
    }

    function clearForm(form) {
        const controls = form.querySelectorAll("input, textarea, select");

        controls.forEach(el => {
            if (el.name === "__RequestVerificationToken") return;
            if (el.disabled) return;

            setZeroLike(el);

            el.dispatchEvent(new Event("input", { bubbles: true }));
            el.dispatchEvent(new Event("change", { bubbles: true }));
        });
    }

    function hideResultFor(form) {
        const result = form.closest("[data-mf-page]")?.querySelector("[data-mf-result]");
        if (result) {
            result.classList.add("d-none");
        }

        const selector = form.getAttribute("data-mf-result");
        if (selector) {
            const el = document.querySelector(selector);
            if (el) el.classList.add("d-none");
        }
    }

    document.addEventListener("click", function (e) {
        const btn = e.target.closest("[data-mf-clear]");
        if (!btn) return;

        e.preventDefault();

        const form = btn.closest("form");
        if (!form) return;

        clearForm(form);
        hideResultFor(form);
    });
})();
