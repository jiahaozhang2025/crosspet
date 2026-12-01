// English strings are matched only at the presentation layer. The original event names,
// character IDs, state files and messages exchanged with the host keep their values.
(async function () {
    if (!navigator.userAgent.includes("Windows")) return;
    const response = await fetch("english.json");
    if (!response.ok) return;
    const entries = await response.json();
    const parts = new Map();
    const han = /[\u3400-\u9fff]/;
    for (const key of Object.keys(entries)) {
        if (key.length < 2) continue;
        const list = parts.get(key[0]) || [];
        list.push(key);
        parts.set(key[0], list);
    }
    for (const list of parts.values()) list.sort((a, b) => b.length - a.length);
    function translate(value) {
        if (!value || !han.test(value)) return value;
        const trimmed = value.trim();
        if (Object.hasOwn(entries, trimmed)) return value.replace(trimmed, () => entries[trimmed]);
        let out = "";
        for (let pos = 0; pos < value.length;) {
            const key = parts.get(value[pos])?.find(k => value.startsWith(k, pos));
            if (!key) { out += value[pos++]; continue; }
            const translation = entries[key];
            if (/[a-z0-9]$/i.test(out) && /^[a-z0-9]/i.test(translation)) out += " ";
            out += translation;
            pos += key.length;
            if (/[a-z0-9]$/i.test(out) && /^[a-z0-9]/i.test(value.slice(pos, pos + 1))) out += " ";
        }
        return out;
    }
    const skip = "script,style,textarea,[contenteditable=true]";
    const attributes = ["title", "alt", "placeholder", "aria-label"];
    function apply(node) {
        if (node.nodeType === Node.TEXT_NODE) {
            if (!node.parentElement || node.parentElement.closest(skip)) return;
            const text = translate(node.data);
            if (text !== node.data) node.data = text;
        } else if (node.nodeType === Node.ELEMENT_NODE && !node.matches(skip)) {
            for (const name of attributes) {
                const value = node.getAttribute(name);
                const translated = translate(value);
                if (value !== translated) node.setAttribute(name, translated);
            }
            for (const child of node.childNodes) apply(child);
        }
    }
    function start() {
        document.documentElement.lang = "en";
        apply(document.documentElement);
        new MutationObserver(records => {
            for (const change of records) {
                if (change.type === "childList") {
                    for (const child of change.addedNodes) apply(child);
                } else if (change.type === "attributes") {
                    const value = change.target.getAttribute(change.attributeName);
                    const translated = translate(value);
                    if (value !== translated) change.target.setAttribute(change.attributeName, translated);
                } else apply(change.target);
            }
        }).observe(document.documentElement, {subtree:true, childList:true, characterData:true,
            attributes:true, attributeFilter:attributes});
    }
    if (document.readyState === "loading") document.addEventListener("DOMContentLoaded", start, {once:true});
    else start();
    const confirmMessage = window.confirm.bind(window);
    window.confirm = msg => confirmMessage(translate(msg));
})();
