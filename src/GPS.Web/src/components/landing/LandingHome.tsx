import { Shield, Key, Navigation, Bell, Smartphone, Headphones, ArrowLeft, ArrowRight } from "lucide-react";
import { useState, useEffect } from "react";

interface HomeProps {
  setRoute: (route: string) => void;
}

export default function LandingHome({ setRoute }: HomeProps) {
  const [activeSlide, setActiveSlide] = useState(0);

  // Images for the middle banner slider
  const bannerSlides = [
    {
      title: "امکان خرید اقساطی ردیاب‌های ترکینو",
      desc: "با همکاری دیجی‌پِی؛ ردیاب هوشمند خود را به صورت اقساطی تهیه کنید و امنیت خودروی خود را امروز تامین کنید.",
      image: "/assets/trackino/ChatGPT Image Jun 25, 2026, 05_29_17 PM.png",
      actionText: "کلیک کنید",
      route: "landing-renew"
    },
    {
      title: "سامانه هوشمند و اپلیکیشن ترکینو",
      desc: "ردیابی زنده، بازبینی مسیرها و خاموش کردن موتور از هر فاصله. نسخه اندروید و iOS آماده دانلود است.",
      image: "/assets/trackino/ChatGPT Image Jun 25, 2026, 05_00_38 PM.png",
      actionText: "دانلود اپلیکیشن",
      route: "landing-apps"
    }
  ];

  useEffect(() => {
    const timer = setInterval(() => {
      setActiveSlide((prev) => (prev + 1) % bannerSlides.length);
    }, 6000);
    return () => clearInterval(timer);
  }, [bannerSlides.length]);

  const features = [
    {
      icon: <Navigation size={32} className="feature-icon" />,
      title: "موقعیت‌یابی زنده",
      desc: "نظارت آنلاین و لحظه‌ای بر روی نقشه با دقت بسیار بالا و سرعت بارگذاری سریع."
    },
    {
      icon: <Key size={32} className="feature-icon" />,
      title: "خاموش کردن از راه دور",
      desc: "امکان قطع برق یا سوخت خودرو با یک کلیک از طریق اپلیکیشن در صورت سرقت."
    },
    {
      icon: <Bell size={32} className="feature-icon" />,
      title: "هشدارهای هوشمند",
      desc: "ارسال پیامک و اعلان در زمان باز شدن درب، وارد شدن ضربه، حمل با جرثقیل و سرعت غیرمجاز."
    },
    {
      icon: <Smartphone size={32} className="feature-icon" />,
      title: "اپلیکیشن اختصاصی",
      desc: "دارای نسخه اندروید، وب اپلیکیشن پیشرفته برای کاربران iOS و دسترسی تحت وب."
    },
    {
      icon: <Shield size={32} className="feature-icon" />,
      title: "۱۲ ماه گارانتی معتبر",
      desc: "تضمین کیفیت قطعات سخت‌افزاری و ارائه خدمات گارانتی تعویض بی قید و شرط."
    },
    {
      icon: <Headphones size={32} className="feature-icon" />,
      title: "پشتیبانی ۲۴ ساعته",
      desc: "پاسخگویی و راهنمایی کارشناسان فنی در تمام روزهای هفته، حتی روزهای تعطیل."
    }
  ];

  return (
    <div className="landing-home-page">
      
      {/* Hero Section styled exactly like the user's first image */}
      <section className="hero-section-styled">
        <div className="hero-styled-bg" style={{ backgroundImage: 'url("/assets/trackino/ChatGPT Image Jun 25, 2026, 05_07_21 PM.png")' }}>
          <div className="hero-styled-overlay">
            <div className="hero-styled-content">
              <h1>آرامش خاطر با</h1>
              <h1 className="hero-bold-title">تکنولوژی ردیابی ایرانی.</h1>
              <p className="hero-subtitle"><strong>ترکینو:</strong> سامانه جامع ردیابی و مدیریت ناوگان.</p>
              <div className="hero-domain">www.trackino.ir</div>
              
              <div className="hero-styled-actions">
                <button onClick={() => setRoute("landing-products")} className="btn-primary-yellow">خرید و امنیت خودرو</button>
                <button onClick={() => setRoute("landing-contact")} className="btn-secondary-white">درخواست مشاوره</button>
              </div>
            </div>
          </div>
        </div>
      </section>

      {/* Middle Banner Section styled like the Lander banner in the second image */}
      <section className="middle-promo-banner-section">
        <div className="middle-banner-container glass">
          <div className="banner-slider-wrapper">
            {bannerSlides.map((slide, idx) => (
              <div key={idx} className={`banner-slide-item ${idx === activeSlide ? "active" : ""}`}>
                <div className="banner-slide-grid">
                  <div className="banner-slide-content">
                    <span className="banner-label-tag">طرح ویژه ترکینو</span>
                    <h2>{slide.title}</h2>
                    <p>{slide.desc}</p>
                    <button onClick={() => setRoute(slide.route)} className="btn-banner-action">
                      {slide.actionText}
                    </button>
                  </div>
                  <div className="banner-slide-image-wrapper">
                    <img src={slide.image} alt={slide.title} className="banner-slide-image" />
                  </div>
                </div>
              </div>
            ))}
          </div>

          {/* Slider controls */}
          <button 
            className="slider-nav-btn prev"
            onClick={() => setActiveSlide((prev) => (prev - 1 + bannerSlides.length) % bannerSlides.length)}
          >
            <ArrowRight size={20} />
          </button>
          <button 
            className="slider-nav-btn next"
            onClick={() => setActiveSlide((prev) => (prev + 1) % bannerSlides.length)}
          >
            <ArrowLeft size={20} />
          </button>

          <div className="banner-slider-dots">
            {bannerSlides.map((_, idx) => (
              <button 
                key={idx} 
                className={`banner-dot ${idx === activeSlide ? "active" : ""}`}
                onClick={() => setActiveSlide(idx)}
              />
            ))}
          </div>
        </div>
      </section>

      {/* Features Grid */}
      <section className="features-section">
        <div className="section-title">
          <h2>قابلیت‌های سامانه ردیابی ترکینو</h2>
          <p>امنیت بی‌نظیر برای انواع وسایل نقلیه شخصی و سازمانی</p>
        </div>
        <div className="features-grid">
          {features.map((feat, idx) => (
            <div key={idx} className="feature-card glass">
              <div className="feature-icon-wrapper">{feat.icon}</div>
              <h3>{feat.title}</h3>
              <p>{feat.desc}</p>
            </div>
          ))}
        </div>
      </section>

      {/* Stats Section */}
      <section className="stats-section glass">
        <div className="stats-container">
          <div className="stat-item">
            <h2>+۵۰,۰۰۰</h2>
            <p>دستگاه فعال</p>
          </div>
          <div className="stat-item">
            <h2>+۱۸۰</h2>
            <p>نمایندگی نصب فعال</p>
          </div>
          <div className="stat-item">
            <h2>۹۹.۹٪</h2>
            <p>پایداری سرورهای داخلی</p>
          </div>
          <div className="stat-item">
            <h2>۲۴/۷</h2>
            <p>پشتیبانی پاسخگو</p>
          </div>
        </div>
      </section>
    </div>
  );
}
