import { getRequiredElement, prefersReducedMotion } from "./utilities.js?v=__BLAZORISE_VERSION__";

export function initializeTableFixedHeader(element, elementId) {
    element = getRequiredElement(element, elementId);

    if (!element)
        return;

    let resizeTimeout = null

    const resizeThottler = () => {
        if (!resizeTimeout) {
            resizeTimeout = setTimeout(function () {
                resizeTimeout = null;
                resizeHandler(element);
            }.bind(this), 66);
        }
    }

    function resizeHandler(element) {
        const thead = element.querySelector("thead:first-child");
        const tableRows = thead.querySelectorAll("tr");
        if (tableRows !== null && tableRows.length > 0) {
            const elementStyle = window.getComputedStyle(element);
            const tableBorderTopWidth = Number.parseFloat(elementStyle.borderTopWidth || "0") || 0;
            let previousRowCellHeight = tableBorderTopWidth;
            for (let i = 0; i < tableRows.length; i++) {
                let currentTh = tableRows[i].querySelectorAll("th");
                currentTh.forEach(x => x.style.top = `${previousRowCellHeight}px`);
                previousRowCellHeight += tableRows[i].offsetHeight || currentTh[0]?.offsetHeight || 0;
            }
        }
    }

    resizeHandler(element);

    // Save reference so destroy can remove it
    element._resizeThottler = resizeThottler;
    window.addEventListener("resize", element._resizeThottler, false);
}

export function destroyTableFixedHeader(element, elementId) {
    element = getRequiredElement(element, elementId);

    if (!element)
        return;

    if (typeof element._resizeThottler === "function") {
        window.removeEventListener("resize", element._resizeThottler);
    }

    const thead = element.querySelector("thead:first-child");
    const tableRows = thead.querySelectorAll("tr");

    if (tableRows !== null && tableRows.length > 0) {
        for (let i = 0; i < tableRows.length; i++) {
            let currentTh = tableRows[i].querySelectorAll("th");
            currentTh.forEach(x => x.style.top = `${0}px`);
        }
    }
}

export function fixedHeaderScrollTableToPixels(element, elementId, pixels) {
    if (element && element.parentElement) {

        element.parentElement.scroll({
            top: pixels,
            behavior: prefersReducedMotion() ? "instant" : "smooth"
        });
    }
}

export function fixedHeaderScrollTableToRow(element, elementId, row) {
    element = getRequiredElement(element, elementId);

    if (!element || !element.parentElement)
        return;

    const targetRow = element.querySelectorAll(":scope > tbody > tr")[row];

    if (!targetRow)
        return;

    const container = element.parentElement;
    const containerRect = container.getBoundingClientRect();
    const rowRect = targetRow.getBoundingClientRect();
    const viewportTop = containerRect.top + container.clientTop;
    const viewportBottom = viewportTop + container.clientHeight;
    let visibleTop = viewportTop;

    // Fixed header cells cover the top of the scrollable area.
    element.querySelectorAll(":scope > thead > tr > th").forEach(cell => {
        visibleTop = Math.max(visibleTop, cell.getBoundingClientRect().bottom);
    });

    if (rowRect.top < visibleTop) {
        container.scrollBy({ top: rowRect.top - visibleTop, behavior: prefersReducedMotion() ? "instant" : "smooth" });
    } else if (rowRect.bottom > viewportBottom) {
        container.scrollBy({ top: rowRect.bottom - viewportBottom, behavior: prefersReducedMotion() ? "instant" : "smooth" });
    }
}

export function initializeResizable(element, elementId, mode) {
    const RESIZER_CLASS = "b-table-resizer";
    const RESIZING_CLASS = "b-table-resizing";
    const RESIZER_HEADER_MODE = 0;
    let cols = null;

    element = getRequiredElement(element, elementId);

    if (element) {
        const thead = element.querySelector("thead:first-child");
        cols = thead.querySelectorAll('tr:first-child > th');
    }

    if (cols) {

        const calculateTableActualHeight = function () {
            let height = 0;
            if (element !== null) {
                const tableRows = element.querySelectorAll('tr');

                tableRows.forEach(x => {
                    let firstCol = x.querySelector('th:first-child,td:first-child');
                    if (firstCol !== null) {
                        height += firstCol.offsetHeight;
                    }
                });
            }
            return height;
        };

        const calculateModeHeight = () => {
            return mode === RESIZER_HEADER_MODE
                ? element !== null
                    ? element.querySelector('tr:first-child > th:first-child').offsetHeight
                    : 0
                : calculateTableActualHeight();
        };

        let actualHeight = calculateModeHeight();

        const createResizableColumn = function (col) {
            if (col.querySelector(`.${RESIZER_CLASS}`) !== null)
                return;

            // if the column already has both min and max width set, then we don't need to resize it
            if (((col.style.minWidth && col.style.maxWidth) || col.dataset.fixedPosition) && !col.dataset.resized) {
                return;
            }

            // Add a resizer element to the column
            const resizer = document.createElement('div');
            resizer.classList.add(RESIZER_CLASS);

            // Set the height
            resizer.style.height = `${actualHeight}px`;

            resizer.addEventListener("click", function (e) {
                e.preventDefault();
                e.stopPropagation();
            });

            let mouseDownDate;
            let mouseUpDate;

            col.addEventListener('click', function (e) {
                let resized = (mouseDownDate !== null && mouseUpDate !== null);
                if (resized) {
                    let currentDate = new Date();

                    // Checks if mouse down was some ms ago, which means click from resizing
                    let elapsedFromMouseDown = currentDate - mouseDownDate;
                    let clickFromResize = elapsedFromMouseDown > 100;

                    // Checks if mouse up was some ms ago, which either means: 
                    // we clicked from resizing just now or 
                    // did not click from resizing and should handle click normally.
                    let elapsedFromMouseUp = currentDate - mouseUpDate;
                    let clickFromResizeJustNow = elapsedFromMouseUp < 100;

                    if (resized && clickFromResize && clickFromResizeJustNow) {
                        e.preventDefault();
                        e.stopPropagation();
                    }
                    mouseDownDate = null;
                    mouseUpDate = null;
                }
            });
            col.appendChild(resizer);

            // Track the current position of mouse
            let startX = 0;
            let startWidth = 0;

            const mouseDownHandler = function (e) {
                mouseDownDate = new Date();

                // Get the current mouse position
                startX = e.clientX;

                // Calculate the current width of column
                const styles = window.getComputedStyle(col);
                startWidth = parseInt(styles.width, 10);

                // Attach listeners for document's events
                document.addEventListener('pointermove', mouseMoveHandler);
                document.addEventListener('pointerup', mouseUpHandler);

                resizer.classList.add(RESIZING_CLASS);
            };

            const mouseMoveHandler = function (e) {
                // Determine how far the mouse has been moved
                const dx = e.clientX - startX;

                resizer.style.height = `${calculateTableActualHeight()}px`;

                // Update the width of column
                const widthStyle = `${startWidth + dx}px`;
                col.style.width = widthStyle;
                col.style.minWidth = widthStyle;
                col.style.maxWidth = widthStyle;
                col.dataset.resized = true;
            };

            // When user releases the mouse, remove the existing event listeners
            const mouseUpHandler = function () {
                mouseUpDate = new Date();

                resizer.classList.remove(RESIZING_CLASS);

                element.querySelectorAll(`.${RESIZER_CLASS}`).forEach(x => x.style.height = `${calculateModeHeight()}px`);

                document.removeEventListener('pointermove', mouseMoveHandler);
                document.removeEventListener('pointerup', mouseUpHandler);
            };

            resizer.addEventListener('pointerdown', mouseDownHandler);
        };


        [].forEach.call(cols, function (col) {
            createResizableColumn(col);
        });
    }
}

export function destroyResizable(element, elementId) {
    if (element !== null) {
        element.querySelectorAll('.b-table-resizer').forEach(x => x.remove());
    }
}