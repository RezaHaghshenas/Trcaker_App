interface FooterProps {
  setRoute: (route: string) => void;
}

export default function LandingFooter({ setRoute }: FooterProps) {
  return (
    <footer className="landing-footer glass">
      <div className="footer-container">
        
        {/* About Trackino */}
        <div className="footer-section">
          <div className="footer-brand">
            <span className="brand-name">ترکینو (Trackino)</span>
            <svg xmlns="http://www.w3.org/2000/svg" width="24" height="22" fill="none" viewBox="0 0 48 46" className="brand-logo" style={{ marginRight: "10px" }}>
              <path fill="#6366f1" d="M25.946 44.938c-.664.845-2.021.375-2.021-.698V33.937a2.26 2.26 0 0 0-2.262-2.262H10.287c-.92 0-1.456-1.04-.92-1.788l7.48-10.471c1.07-1.497 0-3.578-1.842-3.578H1.237c-.92 0-1.456-1.04-.92-1.788L10.013.474c.214-.297.556-.474.92-.474h28.894c.92 0 1.456 1.04.92 1.788l-7.48 10.471c-1.07 1.498 0 3.579 1.842 3.579h11.377c.943 0 1.473 1.088.89 1.83L25.947 44.94z" />
            </svg>
          </div>
          <p className="footer-about">
            سامانه ردیابی هوشمند ترکینو، ارائه‌دهنده راه‌حل‌های پیشرفته موقعیت‌یابی ماهواره‌ای و ضدسرقت سخت‌افزاری برای انواع خودرو، موتورسیکلت و ناوگان پخش سازمانی در ایران.
          </p>
          
          <div className="social-links-styled">
            <a href="https://instagram.com/trackino" target="_blank" rel="noreferrer" className="social-icon instagram" title="اینستاگرام">
              <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" viewBox="0 0 24 24">
                <rect width="20" height="20" x="2" y="2" rx="5" ry="5"/>
                <path d="M16 11.37A4 4 0 1 1 12.63 8 4 4 0 0 1 16 11.37z"/>
                <line x1="17.5" x2="17.51" y1="6.5" y2="6.5"/>
              </svg>
              <span>@trackino</span>
            </a>
            
            <a href="https://t.me/trackino" target="_blank" rel="noreferrer" className="social-icon telegram" title="تلگرام">
              <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" viewBox="0 0 24 24">
                <path d="M21.5 2L2 11.5l6.5 2.5 3 7.5 4-4.5 5.5 4.5z"/>
              </svg>
              <span>@trackino_support</span>
            </a>
          </div>
        </div>

        {/* Quick Links */}
        <div className="footer-section">
          <h3>دسترسی سریع</h3>
          <ul className="footer-links-list">
            <li><button onClick={() => setRoute("landing-home")}>صفحه اصلی</button></li>
            <li><button onClick={() => setRoute("landing-products")}>محصولات ردیاب</button></li>
            <li><button onClick={() => setRoute("landing-apps")}>دانلود اپلیکیشن</button></li>
            <li><button onClick={() => setRoute("landing-agents")}>نمایندگی‌ها</button></li>
            <li><button onClick={() => setRoute("landing-renew")}>تمدید اشتراک</button></li>
          </ul>
        </div>

        {/* Contact Info */}
        <div className="footer-section">
          <h3>تماس با پشتیبانی ترکینو</h3>
          <ul className="contact-list-styled">
            <li>
              <div className="contact-icon-box">
                <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" viewBox="0 0 24 24">
                  <path d="M20 10c0 6-8 12-8 12s-8-6-8-12a8 8 0 0 1 16 0Z"/><circle cx="12" cy="10" r="3"/>
                </svg>
              </div>
              <span>تهران، خیابان شهید بهشتی، خیابان قنبرزاده، کوچه چهارم، پلاک ۲۵</span>
            </li>
            <li>
              <div className="contact-icon-box">
                <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" viewBox="0 0 24 24">
                  <path d="M22 16.92v3a2 2 0 0 1-2.18 2 19.79 19.79 0 0 1-8.63-3.07 19.5 19.5 0 0 1-6-6 19.79 19.79 0 0 1-3.07-8.67A2 2 0 0 1 4.11 2h3a2 2 0 0 1 2 1.72 12.84 12.84 0 0 0 .7 2.81 2 2 0 0 1-.45 2.11L8.09 9.91a16 16 0 0 0 6 6l1.27-1.27a2 2 0 0 1 2.11-.45 12.84 12.84 0 0 0 2.81.7A2 2 0 0 1 22 16.92z"/>
                </svg>
              </div>
              <div className="footer-phones">
                <span style={{ direction: "ltr" }}>۰۲۱-۴۵۵۹۷۰۰۰</span>
                <span className="phone-divider">|</span>
                <span style={{ direction: "ltr" }}>۰۹۱۲۳۴۵۶۷۸۹</span>
              </div>
            </li>
            <li>
              <div className="contact-icon-box">
                <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" viewBox="0 0 24 24">
                  <rect width="20" height="16" x="2" y="4" rx="2"/><path d="m22 7-8.97 5.7a1.94 1.94 0 0 1-2.06 0L2 7"/>
                </svg>
              </div>
              <span>info@trackino.ir</span>
            </li>
          </ul>
        </div>
      </div>

      <div className="footer-bottom">
        <p>© ۱۴۰۵ تمامی حقوق و مالکیت معنوی برای ردیاب ترکینو محفوظ است.</p>
        <button onClick={() => setRoute("admin-panel")} className="admin-portal-link">
          ورود به پنل مدیریت ادمین
        </button>
      </div>
    </footer>
  );
}
