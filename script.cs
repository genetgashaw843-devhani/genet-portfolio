/* =====================================================
   GENET GASHAW PORTFOLIO - script.js
   ===================================================== */

/* Tell the CSS that JavaScript is working.
   (The CSS only hides ".reveal" elements when this class exists.) */
document.documentElement.classList.add("js");

/* Does the visitor prefer less motion? (accessibility setting) */
const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

/* ---------- 1. FIND THE ELEMENTS WE NEED ---------- */
const header = document.getElementById("header");
const navToggle = document.getElementById("nav-toggle");
const navMenu = document.getElementById("nav-menu");
const navLinks = document.querySelectorAll(".nav-link");
const backToTop = document.getElementById("back-to-top");


/* ---------- 2. MOBILE MENU ---------- */
function setMenu(open) {
  navMenu.classList.toggle("open", open);
  navToggle.setAttribute("aria-expanded", String(open));
  navToggle.setAttribute("aria-label", open ? "Close menu" : "Open menu");
  // Switch the icon between the hamburger (bars) and an X
  navToggle.querySelector("i").className = open
    ? "fa-solid fa-xmark"
    : "fa-solid fa-bars";
}

navToggle.addEventListener("click", () => {
  setMenu(!navMenu.classList.contains("open"));
});

// Close the menu after tapping a link
navLinks.forEach((link) => {
  link.addEventListener("click", () => setMenu(false));
});

// Close the menu with the Escape key
document.addEventListener("keydown", (event) => {
  if (event.key === "Escape") setMenu(false);
});


/* ---------- 3. TYPING EFFECT ---------- */
const typingElement = document.getElementById("typing-text");
const words = ["Frontend Developer", "Programmer", "Graphic Designer"];
let wordIndex = 0;
let charIndex = 0;
let deleting = false;

function type() {
  const word = words[wordIndex];

  if (deleting) {
    charIndex--;
  } else {
    charIndex++;
  }
  typingElement.textContent = word.substring(0, charIndex);

  let delay = deleting ? 50 : 100;

  if (!deleting && charIndex === word.length) {
    delay = 1500;                 // pause when the word is complete
    deleting = true;
  } else if (deleting && charIndex === 0) {
    deleting = false;
    wordIndex = (wordIndex + 1) % words.length;
    delay = 400;
  }
  setTimeout(type, delay);
}

if (reducedMotion) {
  typingElement.textContent = words[0];   // no animation: show one static title
} else {
  type();
}


/* ---------- 4. SCROLL REVEAL ANIMATION ---------- */
const revealItems = document.querySelectorAll(".reveal");

if ("IntersectionObserver" in window) {
  const revealObserver = new IntersectionObserver(
    (entries) => {
      entries.forEach((entry) => {
        if (entry.isIntersecting) {
          entry.target.classList.add("visible");
          revealObserver.unobserve(entry.target);   // animate only once
        }
      });
    },
    { threshold: 0.12 }
  );
  revealItems.forEach((item) => revealObserver.observe(item));
} else {
  // Very old browser: just show everything
  revealItems.forEach((item) => item.classList.add("visible"));
}


/* ---------- 5. ACTIVE MENU LINK + BACK-TO-TOP BUTTON ---------- */
// Each menu link points to a section, for example href="#about"
const sections = Array.from(navLinks)
  .map((link) => document.querySelector(link.getAttribute("href")))
  .filter(Boolean);

function onScroll() {
  // Find the last section that has reached the top of the screen
  const position = window.scrollY + header.offsetHeight + 80;
  let current = sections[0];
  sections.forEach((section) => {
    if (section.offsetTop <= position) current = section;
  });

  // At the very bottom of the page, highlight the last section
  const atBottom =
    window.innerHeight + window.scrollY >= document.body.offsetHeight - 2;
  if (atBottom) current = sections[sections.length - 1];

  navLinks.forEach((link) => {
    link.classList.toggle("active", link.getAttribute("href") === "#" + current.id);
  });

  // Show the back-to-top button after scrolling down a bit
  backToTop.classList.toggle("show", window.scrollY > 400);
}

window.addEventListener("scroll", onScroll, { passive: true });
onScroll();   // run once when the page loads

backToTop.addEventListener("click", () => {
  window.scrollTo({ top: 0, behavior: reducedMotion ? "auto" : "smooth" });
});


/* ---------- 6. PROJECT FILTER ---------- */
const filterButtons = document.querySelectorAll(".filter-btn");
const projectCards = document.querySelectorAll(".project-card");

filterButtons.forEach((button) => {
  button.addEventListener("click", () => {
    const filter = button.dataset.filter;   // reads data-filter="..."

    // Move the "active" look to the clicked button
    filterButtons.forEach((b) => b.classList.remove("active"));
    button.classList.add("active");

    // Show matching cards, hide the others
    projectCards.forEach((card) => {
      const matches = filter === "all" || card.dataset.category === filter;
      card.classList.toggle("hide", !matches);
    });
  });
});


/* ---------- 7. LIGHTBOX (large image viewer) ---------- */
const lightbox = document.getElementById("lightbox");
const lightboxImg = document.getElementById("lightbox-img");
const lightboxClose = document.getElementById("lightbox-close");
const galleryItems = document.querySelectorAll(".gallery-item");
let lastFocused = null;

function openLightbox(item) {
  const img = item.querySelector("img");
  lightboxImg.src = img.src;
  lightboxImg.alt = img.alt;
  lastFocused = item;                 // remember where we were
  lightbox.hidden = false;
  document.body.style.overflow = "hidden";   // stop the page scrolling behind
  lightboxClose.focus();
}

function closeLightbox() {
  lightbox.hidden = true;
  lightboxImg.src = "";
  document.body.style.overflow = "";
  if (lastFocused) lastFocused.focus();      // go back to the clicked picture
}

galleryItems.forEach((item) => {
  item.addEventListener("click", () => openLightbox(item));
});

lightboxClose.addEventListener("click", closeLightbox);

// Clicking the dark area (not the picture) also closes it
lightbox.addEventListener("click",