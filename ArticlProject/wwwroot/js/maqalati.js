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

  document.querySelectorAll("img.mq-avatar, img.mq-article-avatar, img.mq-preview-avatar").forEach(function (img) {
    img.addEventListener("error", function () {
      if (img.getAttribute("data-mq-fallback") === "1") return;
      img.setAttribute("data-mq-fallback", "1");
      var mono = document.createElement("span");
      mono.className = "mq-monogram";
      mono.setAttribute("aria-hidden", "true");
      var label = (img.getAttribute("alt") || "م").trim();
      mono.textContent = label ? label.charAt(0) : "م";
      img.replaceWith(mono);
    });
  });

  document.querySelectorAll(".mq-card-media img, .mq-spotlight-media img, img.mq-article-cover, img.mq-thumb").forEach(function (img) {
    img.addEventListener("error", function () {
      if (img.getAttribute("data-mq-fallback") === "1") return;
      img.setAttribute("data-mq-fallback", "1");
      var fallback = document.createElement("div");
      fallback.className = "mq-cover-fallback";
      fallback.innerHTML = "<span>مقال</span>";
      img.replaceWith(fallback);
    });
  });

  document.querySelectorAll("[data-mq-copy-link]").forEach(function (btn) {
    btn.addEventListener("click", function () {
      var url = window.location.href;
      function done() {
        var toast = document.createElement("div");
        toast.className = "mq-toast mq-toast-success";
        toast.innerHTML = "<i class='fa fa-check-circle'></i><span>تم نسخ رابط المقال</span>";
        var stack = document.querySelector(".mq-toast-stack");
        if (!stack) {
          stack = document.createElement("div");
          stack.className = "mq-toast-stack";
          document.body.appendChild(stack);
        }
        stack.appendChild(toast);
        setTimeout(function () { toast.remove(); }, 2800);
      }
      if (navigator.clipboard && navigator.clipboard.writeText) {
        navigator.clipboard.writeText(url).then(done).catch(done);
      } else {
        done();
      }
    });
  });

  document.querySelectorAll("[data-mq-toast]").forEach(function (toast) {
    setTimeout(function () { toast.classList.add("is-hiding"); }, 3200);
    setTimeout(function () { toast.remove(); }, 3800);
  });

  var path = (window.location.pathname || "").toLowerCase();
  document.querySelectorAll(".mq-side-nav a[data-mq-match]").forEach(function (link) {
    var match = (link.getAttribute("data-mq-match") || "").toLowerCase();
    if (match && path.indexOf(match) === 0) link.classList.add("is-active");
  });
})();
