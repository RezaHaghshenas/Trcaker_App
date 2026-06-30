import { Download, Globe, Smartphone, ShieldCheck } from "lucide-react";

export default function AppDownloads() {
  return (
    <div className="landing-downloads-page">
      <div className="section-title">
        <h2>دانلود اپلیکیشن ردیاب ترکینو</h2>
        <p>کنترل کامل وسیله نقلیه در دستان شما؛ در سیستم‌عامل‌های اندروید، iOS و وب</p>
      </div>

      <div className="downloads-layout glass">
        <div className="downloads-mockup">
          <img 
            src="/assets/trackino/ChatGPT Image Jun 25, 2026, 05_21_28 PM.png" 
            alt="Trackino App Mockup" 
            className="app-screenshot-image"
          />
        </div>
        
        <div className="downloads-info-panel">
          <h2>نسخه موبایل و سامانه تحت وب</h2>
          <p className="downloads-desc">
            با استفاده از اپلیکیشن ترکینو می‌توانید در هر لحظه موقعیت مکانی خودروی خود را ردیابی کرده، مسیرهای پیموده شده قبلی را بررسی کنید و فرامین خاموش‌کن یا هشدارهای امنیتی را دریافت کنید.
          </p>

          <div className="download-methods-list">
            <div className="download-method-item">
              <div className="method-icon-wrapper">
                <Smartphone size={24} className="method-icon" />
              </div>
              <div className="method-details">
                <h3>نسخه اندروید (Android)</h3>
                <p>پشتیبانی از اندروید ۵ به بالا با نصب روان و سبک.</p>
                <div className="method-buttons">
                  <a href="#" className="btn-primary" onClick={(e) => e.preventDefault()}>
                    <Download size={16} />
                    <span>دانلود مستقیم APK</span>
                  </a>
                  <a href="#" className="btn-secondary" onClick={(e) => e.preventDefault()}>
                    <span>گوگل پلی</span>
                  </a>
                  <a href="#" className="btn-secondary" onClick={(e) => e.preventDefault()}>
                    <span>کافه بازار</span>
                  </a>
                </div>
              </div>
            </div>

            <div className="download-method-item">
              <div className="method-icon-wrapper">
                <Globe size={24} className="method-icon" />
              </div>
              <div className="method-details">
                <h3>نسخه iOS و وب‌اپلیکیشن (PWA)</h3>
                <p>کاربران آیفون می‌توانند بدون نیاز به نصب اپ استورهای ایرانی، از وب‌اپلیکیشن استفاده نمایند.</p>
                <div className="method-buttons">
                  <a href="#" className="btn-primary" onClick={(e) => e.preventDefault()}>
                    <Globe size={16} />
                    <span>ورود به وب‌اپلیکیشن ترکینو</span>
                  </a>
                </div>
                <ul className="ios-instructions">
                  <li>۱. لینک بالا را در مرورگر Safari آیفون باز کنید.</li>
                  <li>۲. دکمه Share (پایین صفحه) را لمس کنید.</li>
                  <li>۳. گزینه Add to Home Screen را انتخاب نمایید.</li>
                </ul>
              </div>
            </div>
          </div>

          <div className="security-banner">
            <ShieldCheck size={20} className="security-banner-icon" />
            <span>اتصال امن به سرورهای داخلی و رمزنگاری دیتای موقعیت‌یابی کاربران.</span>
          </div>
        </div>
      </div>
    </div>
  );
}
