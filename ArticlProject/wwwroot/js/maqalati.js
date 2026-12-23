(function () {
  var admin = document.querySelector(".mq-admin");
  var toggle = document.querySelector("[data-mq-sidebar-toggle]");
  var overlay = document.querySelector("[data-mq-sidebar-overlay]");

  function closeSidebar() {
    if (admin) admin.classList.remove("sidebar-open");
  }

  if (toggle && admin) {
    toggle.addEventListener("click", function () {
      admin.classList.toggle("sidebar-open");
    });
  }

  if (overlay) {
    overlay.addEventListener("click", closeSidebar);
  }

  document.querySelectorAll("[data-mq-preview]").forEach(function (input) {
    input.addEventListener("change", function () {
      var target = document.querySelector(input.getAttribute("data-mq-preview"));
      if (!target || !input.files || !input.files[0]) return;
      var file = input.files[0];
      if (!file.type || file.type.indexOf("image/") !== 0) return;
      var reader = new FileReader();
      reader.onload = function (e) {
        target.src = e.target.result;
        target.classList.add("is-visible");
      };
      reader.readAsDataURL(file);
    });
  });

  var scrollBtn = document.querySelector(".mq-scrolltop");
  if (scrollBtn) {
    window.addEventListener("scroll", function () {
      if (window.scrollY > 320) scrollBtn.classList.add("is-visible");
      else scrollBtn.classList.remove("is-visible");
    });
  }

  document.querySelectorAll("img").forEach(function (img) {
    img.addEventListener("error", function () {
      if (img.getAttribute("data-mq-fallback") === "1") return;
      img.setAttribute("data-mq-fallback", "1");
      img.src = "/img/profile.png";
    });
  });

  var path = (window.location.pathname || "").toLowerCase();
  document.querySelectorAll(".mq-side-nav a[data-mq-match]").forEach(function (link) {
    var match = (link.getAttribute("data-mq-match") || "").toLowerCase();
    if (match && path.indexOf(match) === 0) link.classList.add("is-active");
  });
})();
