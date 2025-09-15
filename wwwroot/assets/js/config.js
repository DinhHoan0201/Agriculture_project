
'use strict';


let config = {
    colors: {
        primary: '#4BAF47',
        secondary: '#EEC044',
        success: '#C5CE38',
        info: '#03c3ec',
        warning: '#ffab00',
        danger: '#ff3e1d',
        dark: '#233446',
        black: '#000',
        white: '#fff',
        body: '#f4f5fb',
        headingColor: '#566a7f',
        axisColor: '#a1acb8',
        borderColor: '#eceef1'
    }
};
function hexToRgb(hex) {
    hex = hex.replace(/^#/, '');
    if (hex.length === 3) {
        hex = hex.split('').map(x => x + x).join('');
    }
    let bigint = parseInt(hex, 16);
    let r = (bigint >> 16) & 255;
    let g = (bigint >> 8) & 255;
    let b = bigint & 255;
    return `${r}, ${g}, ${b}`;
}

document.addEventListener("DOMContentLoaded", function () {
    for (let key in config.colors) {
        document.documentElement.style.setProperty(`--bs-${key}`, config.colors[key]);
        document.documentElement.style.setProperty(`--bs-${key}-rgb`, hexToRgb(config.colors[key]));
    }
});