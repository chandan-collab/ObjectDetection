window.onload = function () {
    const originalImg = new Image();
    const editorImg = new Image();

    const editorCanvas = new fabric.Canvas('editorCanvas', {
        selection: true,
        preserveObjectStacking: true
    });

    // Load detected image as canvas background
    //editorImg.onload = () => {
    //    fabric.Image.fromURL(window.detectedImagePath, function (img) {
    //        img.selectable = false;
    //        //editorCanvas.setBackgroundImage(img, editorCanvas.renderAll.bind(editorCanvas), {
    //            //scaleX: .6,
    //            //scaleY: .3
    //        });
    //    });
    //};
    //editorImg.src = window.detectedImagePath;

    // Draw detected shapes as polygons
    const shapes = window.detectedShapes || [];
    shapes.forEach((shape, index) => {
        const points = shape.Points.map(p => ({ x: p.X, y: p.Y }));

        const polygon = new fabric.Polygon(points, {
            fill: 'rgba(0, 0, 0, 0)',   // making transparent
            stroke: 'black',            //  border
            strokeWidth: 2,
            selectable: true,           // allow user to select outline
            hasBorders: true,
            hasControls: false,
            objectCaching: false,
            shapeIndex: index
        });

        editorCanvas.add(polygon);
    });

    // OPTIONAL: If you want all polygons to always be yellow-highlighted
    //editorCanvas.getObjects().forEach(obj => {
    //    if (obj.type === 'polygon') {
    //        obj.set({ stroke: 'yellow' });
    //    }
    //});
    //editorCanvas.renderAll();

    // OR (if you want all selected ones to be highlighted differently)

    // On selection created (new selection group)
    editorCanvas.on('selection:created', function (e) {
        e.selected.forEach(obj => {
            if (obj.type === 'polygon') {
                obj.set({ stroke: 'red' });
            }
        });
        editorCanvas.renderAll();
    });

    // On selection updated (e.g., Ctrl + click to add/remove selection)
    editorCanvas.on('selection:updated', function (e) {
        e.selected.forEach(obj => {
            if (obj.type === 'polygon') {
                obj.set({ stroke: 'red' });
            }
        });
        editorCanvas.renderAll();
    });

    // On selection cleared (clicked empty space — nothing selected)
    editorCanvas.on('selection:cleared', function () {
        editorCanvas.getObjects().forEach(obj => {
            if (obj.type === 'polygon') {
                obj.set({ stroke: 'green' }); // Reset all when nothing is selected
            }
        });
        editorCanvas.renderAll();
    });

    // Load original image separately
    originalImg.onload = () => {
        const ctx = document.getElementById("originalCanvas").getContext("2d");
        ctx.drawImage(originalImg, 0, 0, 600, 400);
    };
    originalImg.src = window.originalImagePath;
};
