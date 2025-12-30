(function () {
    "use strict";

    function isStepsField(el) {
        const name = (el.getAttribute("name") || "").toLowerCase();
        const id = (el.getAttribute("id") || "").toLowerCase();
        return name.endsWith(".steps") || name === "steps" || id.endsWith("_steps") || id.endsWith("steps");
    }

    // ---------- Clear All behavior (mostly zeros) ----------
    function setClearValue(el) {
        const tag = el.tagName.toLowerCase();
        const type = (el.getAttribute("type") || "").toLowerCase();

        // explicit default overrides (if you set it)
        const def = el.getAttribute("data-mf-default");
        if (def !== null) {
            el.value = def;
            return;
        }

        if (tag === "input") {
            if (type === "number") {
                // Steps should go to default value, not 0
                if (isStepsField(el)) {
                    if (el.defaultValue && el.defaultValue.trim() !== "") {
                        el.value = el.defaultValue;
                    } else {
                        el.value = "2000"; // fallback
                    }
                    return;
                }
                el.value = "0";
                return;
            }

            if (type === "checkbox" || type === "radio") {
                el.checked = false;
                return;
            }

            if (type === "hidden") {
                // keep antiforgery/internal state intact
                return;
            }

            // text-ish inputs
            el.value = "0";
            return;
        }

        if (tag === "textarea") {
            el.value = "";
            return;
        }

        if (tag === "select") {
            el.selectedIndex = 0;
            return;
        }
    }

    // ---------- Reset Defaults behavior (restore DOM defaults) ----------
    function setDefaultValue(el) {
        const tag = el.tagName.toLowerCase();
        const type = (el.getAttribute("type") || "").toLowerCase();

        // if you explicitly want to override defaults from code:
        // you can keep data-mf-default as higher priority
        const def = el.getAttribute("data-mf-default");
        if (def !== null) {
            el.value = def;
            return;
        }

        if (tag === "input") {
            if (type === "checkbox" || type === "radio") {
                el.checked = el.defaultChecked;
                return;
            }

            if (type === "hidden") {
                return;
            }

            // For inputs, defaultValue is what was initially rendered by Razor
            el.value = el.defaultValue ?? "";
            return;
        }

        if (tag === "textarea") {
            el.value = el.defaultValue ?? "";
            return;
        }

        if (tag === "select") {
            // restore defaultSelected option, else first option
            const opts = Array.from(el.options);
            const defOpt = opts.find(o => o.defaultSelected) || opts[0];
            if (defOpt) el.value = defOpt.value;
            return;
        }
    }

    function clearForm(form) {
        const controls = form.querySelectorAll("input, textarea, select");
        controls.forEach(el => {
            if (el.name === "__RequestVerificationToken") return;
            if (el.disabled) return;

            setClearValue(el);

            el.dispatchEvent(new Event("input", { bubbles: true }));
            el.dispatchEvent(new Event("change", { bubbles: true }));
        });
    }

    function resetDefaults(form) {
        const controls = form.querySelectorAll("input, textarea, select");
        controls.forEach(el => {
            if (el.name === "__RequestVerificationToken") return;
            if (el.disabled) return;

            setDefaultValue(el);

            el.dispatchEvent(new Event("input", { bubbles: true }));
            el.dispatchEvent(new Event("change", { bubbles: true }));
        });
    }

    function hideResultFor(form) {
        // Prefer explicit per-form selector:
        // <form data-mf-result="#result-helix">
        const selector = form.getAttribute("data-mf-result");
        if (selector) {
            const res = document.querySelector(selector);
            if (res) res.classList.add("d-none");
            return;
        }

        // Otherwise find candidates but NEVER hide something that contains the form
        const page = form.closest("[data-mf-page]");
        if (!page) return;

        const candidates = Array.from(page.querySelectorAll("[data-mf-result]"));
        const res = candidates.find(x => !x.contains(form)); // key fix
        if (res) res.classList.add("d-none");
    }

    document.addEventListener("click", function (e) {
        const clearBtn = e.target.closest("[data-mf-clear]");
        const resetBtn = e.target.closest("[data-mf-reset]");

        if (!clearBtn && !resetBtn) return;

        e.preventDefault();

        const btn = clearBtn || resetBtn;
        const form = btn.closest("form");
        if (!form) return;

        if (clearBtn) clearForm(form);
        if (resetBtn) resetDefaults(form);

        hideResultFor(form);
    });
})();
