'use strict';
var theme = {
    init: function () {
        theme.stickyHeader();
        theme.scrollAnimations();
        theme.slideInLeft();
    },

    stickyHeader: () => {
        const navbarWrapper = document.querySelector('.navbar');
        if (!navbarWrapper) return;

        var options = {
            offset: 200,
            offsetSide: 'top',
            classes: {
                clone: 'navbar-clone',
                stick: 'navbar-clone--stick',
                unstick: 'navbar-clone--unstick',
            },
            onStick: function () {
                const el = this.clonedElem;
                el.style.display = 'block';
                el.classList.add('animate__animated', 'animate__fadeInDown');
                setTimeout(() => {
                    el.classList.remove('animate__animated', 'animate__fadeInDown');
                }, 1000); 
            },
            onUnstick: function () {
                const el = this.clonedElem;
                el.classList.add('animate__animated', 'animate__fadeOutUp');
                setTimeout(() => {
                    el.style.display = 'none';
                    el.classList.remove('animate__animated', 'animate__fadeOutUp');
                }, 1000); 
            }
        
        };

        new Headhesive('.navbar', options);
    },
    scrollAnimations: function () {
        const observer = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                const el = entry.target;
                if (entry.isIntersecting) {
                    el.style.opacity = "1";
                    el.classList.remove("animate__zoomIn");
                    void el.offsetWidth; 
                    el.classList.add("animate__animated", "animate__zoomIn");
                } else {
                    el.style.opacity = "0";
                    el.classList.remove("animate__zoomIn", "animate__animated");
                }
            });
        }, { threshold: 0.2 });

        document.querySelectorAll(".fade-on-scroll").forEach(el => {
            el.style.opacity = "0";
            observer.observe(el);
        });
    },
    slideInLeft: function () {
        document.addEventListener("DOMContentLoaded", function () {
            const grid = document.getElementById("productGrid");
            if (grid) {
                grid.classList.add("animate__fadeInLeft"); 
            }
        });
    }
    
};

theme.init();
