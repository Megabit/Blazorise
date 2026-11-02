import { registerDisconnectCleanup, unregisterDisconnectCleanup } from "../Blazorise/utilities.js?v=__BLAZORISE_VERSION__";

const instances = new WeakMap();
const openDialogs = new Set();
let hadDialogOpenClass = false;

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

    if (openDialogs.size === 0) {
        hadDialogOpenClass = document.documentElement.classList.contains("dialog-open");
    }

    openDialogs.add(element);
    document.documentElement.classList.add("dialog-open");
    element.classList.remove("hiding");

    try {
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
    }

    if (instance.previousFocus?.isConnected && !element.contains(instance.previousFocus)
        && (!document.activeElement || document.activeElement === document.body || element.contains(document.activeElement))) {
        instance.previousFocus.focus({ preventScroll: true });
    }
}