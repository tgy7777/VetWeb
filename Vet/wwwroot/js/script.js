// Menü Toggle 
document.getElementById("menuToggle").addEventListener("click", function() {
    document.getElementById("navbar").classList.toggle("open");
});

let currentSlide = 0;
const slides = document.querySelectorAll("#slider .slider-image");

function showSlide(index) {
    slides.forEach((slide, i) => {
        slide.style.display = i === index ? "block" : "none";
    });
}

function prevSlide() {
    currentSlide = (currentSlide - 1 + slides.length) % slides.length;
    showSlide(currentSlide);
}

function nextSlide() {
    currentSlide = (currentSlide + 1) % slides.length;
    showSlide(currentSlide);
}

// İlk slaytı göster
showSlide(currentSlide);

// Otomatik geçiş 3 saniye
setInterval(nextSlide, 3000); 

function scrollToTop() {
    window.scrollTo({
        top: 0,
        behavior: "smooth" // Yumuşak kaydırma
    });
}





