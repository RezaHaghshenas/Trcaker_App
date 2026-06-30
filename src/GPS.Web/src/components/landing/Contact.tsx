import { MapPin, Phone, Mail, Clock, Send, ShieldCheck } from "lucide-react";
import { useState, useEffect, useRef } from "react";
import maplibregl from "maplibre-gl";
import "maplibre-gl/dist/maplibre-gl.css";

export default function Contact() {
  const [formData, setFormData] = useState({ name: "", mobile: "", subject: "", message: "" });
  const [submitted, setSubmitted] = useState(false);
  const mapContainer = useRef<HTMLDivElement | null>(null);

  // Initialize MapLibre Map
  useEffect(() => {
    if (!mapContainer.current) return;

    // Coordinate for Tehran (Approximate central location for the office)
    const tehranCoords: [number, number] = [51.428, 35.738];

    const map = new maplibregl.Map({
      container: mapContainer.current,
      style: "https://basemaps.cartocdn.com/gl/dark-matter-gl-style/style.json",
      center: tehranCoords,
      zoom: 14
    });

    // Add Marker
    new maplibregl.Marker({ color: "#6366f1" })
      .setLngLat(tehranCoords)
      .addTo(map);

    return () => map.remove();
  }, []);

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!formData.name || !formData.mobile || !formData.message) return;

    // Save message to localStorage so Admin panel can retrieve it
    const existingMessages = JSON.parse(localStorage.getItem("admin_messages") || "[]");
    const newMsg = {
      id: Date.now(),
      name: formData.name,
      mobile: formData.mobile,
      subject: formData.subject || "تماس عمومی",
      message: formData.message,
      date: new Date().toLocaleDateString("fa-IR"),
      read: false
    };

    localStorage.setItem("admin_messages", JSON.stringify([newMsg, ...existingMessages]));

    setSubmitted(true);
    setFormData({ name: "", mobile: "", subject: "", message: "" });
    setTimeout(() => setSubmitted(false), 5000);
  };

  return (
    <div className="landing-contact-page">
      <div className="section-title">
        <h2>تماس با ما و درباره ما</h2>
        <p>با ما در ارتباط باشید؛ آماده پاسخگویی به سوالات، ثبت سفارش خرید و اعطای نمایندگی هستیم</p>
      </div>

      <div className="contact-layout-grid">
        {/* Contact Info & Map */}
        <div className="contact-info-panel glass">
          <h3>دفتر مرکزی ترکینو</h3>
          <p style={{ color: "var(--text-secondary)", fontSize: "14px", lineHeight: "1.8", marginBottom: "20px" }}>
            شرکت ترکینو ارائه‌دهنده ردیاب‌های ماهواره‌ای هوشمند و مدیریت ناوگان با سال‌ها تجربه در صنعت امنیت خودرو.
          </p>

          <div className="quick-contacts-list">
            <div className="q-contact-item">
              <MapPin size={20} className="q-icon" />
              <div>
                <h4>آدرس دفتر</h4>
                <p>تهران، خیابان شهید بهشتی، خیابان قنبرزاده، بعد از خیابان خرمشهر، کوچه چهارم، پلاک ۲۵</p>
              </div>
            </div>
            <div className="q-contact-item">
              <Phone size={20} className="q-icon" />
              <div>
                <h4>شماره تلفن</h4>
                <p style={{ direction: "ltr", textAlign: "right" }}>۰۲۱-۴۵۵۹۷۰۰۰</p>
              </div>
            </div>
            <div className="q-contact-item">
              <Mail size={20} className="q-icon" />
              <div>
                <h4>آدرس ایمیل</h4>
                <p>info@trackino.ir</p>
              </div>
            </div>
            <div className="q-contact-item">
              <Clock size={20} className="q-icon" />
              <div>
                <h4>ساعات کاری</h4>
                <p>شنبه تا چهارشنبه ۸:۳۰ الی ۱۷:۰۰ | پنجشنبه ۸:۳۰ الی ۱۳:۰۰</p>
              </div>
            </div>
          </div>

          {/* Interactive Map */}
          <div ref={mapContainer} className="contact-map-container" />
        </div>

        {/* Contact Form */}
        <div className="contact-form-panel glass">
          <h3>ارسال پیام مستقیم</h3>
          <p style={{ color: "var(--text-secondary)", fontSize: "13px", marginBottom: "20px" }}>
            فرم زیر را پر کنید؛ کارشناسان ما در سریع‌ترین زمان ممکن با شما تماس خواهند گرفت.
          </p>
          
          <form onSubmit={handleSubmit} className="contact-form">
            <div className="form-group">
              <label>نام و نام خانوادگی *</label>
              <input 
                type="text" 
                required
                value={formData.name}
                onChange={(e) => setFormData({ ...formData, name: e.target.value })}
                className="form-input"
                style={{ direction: "rtl" }}
              />
            </div>

            <div className="form-group">
              <label>شماره موبایل *</label>
              <input 
                type="tel" 
                required
                value={formData.mobile}
                onChange={(e) => setFormData({ ...formData, mobile: e.target.value })}
                className="form-input"
                style={{ direction: "ltr", textAlign: "right" }}
              />
            </div>

            <div className="form-group">
              <label>موضوع</label>
              <input 
                type="text" 
                value={formData.subject}
                onChange={(e) => setFormData({ ...formData, subject: e.target.value })}
                className="form-input"
                style={{ direction: "rtl" }}
              />
            </div>

            <div className="form-group">
              <label>متن پیام *</label>
              <textarea 
                required
                rows={5}
                value={formData.message}
                onChange={(e) => setFormData({ ...formData, message: e.target.value })}
                className="form-input"
                style={{ direction: "rtl", resize: "none", padding: "12px" }}
              />
            </div>

            {submitted && (
              <div className="renew-step-success" style={{ padding: "10px 15px", display: "flex", alignItems: "center", gap: "10px", backgroundColor: "rgba(16, 185, 129, 0.1)", border: "1px solid var(--success)", borderRadius: "8px", color: "var(--success)", marginBottom: "15px" }}>
                <ShieldCheck size={18} />
                <span>پیام شما با موفقیت ارسال شد. کارشناسان ما به زودی با شما تماس می‌گیرند.</span>
              </div>
            )}

            <button type="submit" className="btn-primary" style={{ display: "flex", justifyContent: "center", alignItems: "center", gap: "10px" }}>
              <Send size={16} />
              <span>ارسال پیام</span>
            </button>
          </form>
        </div>
      </div>
    </div>
  );
}
