import { registerDisconnectCleanup, unregisterDisconnectCleanup } from "../Blazorise/utilities.js?v=__BLAZORISE_VERSION__";

const instances = new WeakMap();
const openDialogs = new Set();
let hadDialogOpenClass = false;
let scrollLockStyles = [];

export function open(element, scrollToTop) {
    if (!element || !element.isConnected) {
        return;
    }

    let instance = instances.get(element);
    if (instance) {
        instance.generation++;
        element.classList.remove("hiding");
        return;
    }

    // The shared closable observer owns Escape and outside-interaction decisions.
    // Suppress the browser's independent close so a cancelled Closing remains open.
    const onCancel = event => event.preventDefault();

    instance = {
        generation: 0,
        onCancel,
        previousFocus: document.activeElement,
        cleanupId: null
    };

    instances.set(element, instance);
    element.addEventListener("cancel", onCancel);
    instance.cleanupId = registerDisconnectCleanup(element, () => release(element, instance));

    const firstDialog = openDialogs.size === 0;
    openDialogs.add(element);
    element.classList.remove("hiding");

    try {
        if (firstDialog) {
            lockPageScroll();
        }

        if (element.dataset.modal === "false") {
            element.show();
        } else {
            element.showModal();
        }
    } catch (error) {
        release(element, instance);
        throw error;
    }

    if (scrollToTop) {
        element.scrollTop = 0;
        const body = element.querySelector(".dialog-body, .drawer-body");
        if (body) {
            body.scrollTop = 0;
        }
    }
}

export async function close(element) {
    const instance = element && instances.get(element);
    if (!instance) {
        return;
    }

    const generation = ++instance.generation;
    element.classList.add("hiding");

    // Read styles before collecting transitions so closing remains in the top layer.
    getComputedStyle(element).opacity;
    await Promise.allSettled(element.getAnimations().filter(animation => animation instanceof CSSTransition).map(animation => animation.finished));

    if (instances.get(element) !== instance || instance.generation !== generation) {
        return;
    }

    if (element.open) {
        element.close();
    }

    release(element, instance);
}

function release(element, instance) {
    if (instances.get(element) !== instance) {
        return;
    }

    unregisterDisconnectCleanup(instance.cleanupId);
    element.removeEventListener("cancel", instance.onCancel);
    instances.delete(element);
    openDialogs.delete(element);

    if (openDialogs.size === 0 && !hadDialogOpenClass) {
        document.documentElement.classList.remove("dialog-open");

        for (const { element, property, value, priority } of scrollLockStyles) {
            if (value) {
                element.style.setProperty(property, value, priority);
            } else {
                element.style.removeProperty(property);
            }
        }

        scrollLockStyles = [];
    }

    if (instance.previousFocus?.isConnected && !element.contains(instance.previousFocus)
        && (!document.activeElement || document.activeElement === document.body || element.contains(document.activeElement))) {
        instance.previousFocus.focus({ preventScroll: true });
    }
}

function lockPageScroll() {
    const root = document.documentElement;
    hadDialogOpenClass = root.classList.contains("dialog-open");
    if (hadDialogOpenClass) {
        return;
    }

    const viewportWidth = root.clientWidth;
    const viewportLeft = root.clientLeft;
    root.classList.add("dialog-open");

    // Measure the actual change so overlay scrollbars and stable gutters need no padding.
    const scrollbarWidth = root.clientWidth - viewportWidth;
    if (scrollbarWidth <= 0) {
        return;
    }

    const property = root.clientLeft < viewportLeft ? "padding-left" : "padding-right";
    const elements = new Set([document.body, ...document.querySelectorAll(".fixed-top, .fixed-bottom, .is-fixed")]);

    // Read every original value before changing an ancestor's layout.
    scrollLockStyles = Array.from(elements)
        .filter(element => element === document.body || (!element.closest("dialog")
            && getComputedStyle(element).position === "fixed"
            && element.getBoundingClientRect().width >= viewportWidth))
        .map(element => ({
            element,
            property,
            value: element.style.getPropertyValue(property),
            priority: element.style.getPropertyPriority(property),
            padding: Number.parseFloat(getComputedStyle(element).getPropertyValue(property)) || 0
        }));

    for (const { element, padding } of scrollLockStyles) {
        element.style.setProperty(property, `${padding + scrollbarWidth}px`, "important");
    }
}