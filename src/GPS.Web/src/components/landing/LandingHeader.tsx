import { Sun, Moon, Menu, X } from "lucide-react";
import { useState } from "react";

interface HeaderProps {
  currentRoute: string;
  setRoute: (route: string) => void;
  theme: "dark" | "light";
  setTheme: (theme: "dark" | "light") => void;
  isLoggedIn: boolean;
}

export default function LandingHeader({ currentRoute, setRoute, theme, setTheme, isLoggedIn }: HeaderProps) {
  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);

  const menuItems = [
    { id: "landing-home", label: "صفحه اصلی" },
    { id: "landing-products", label: "محصولات" },
    { id: "landing-apps", label: "دانلود اپلیکیشن" },
    { id: "landing-agents", label: "نمایندگی‌ها" },
    { id: "landing-renew", label: "تمدید اشتراک" },
    { id: "landing-blog", label: "وبلاگ" },
    { id: "landing-contact", label: "تماس با ما" },
  ];

  return (
    <header className="landing-header glass">
      <div className="header-container">
        <div className="header-left">
          <button 
            onClick={() => setRoute(isLoggedIn ? "dashboard" : "client-login")} 
            className="btn-header-login-yellow"
          >
            {isLoggedIn ? "ورود به پنل ردیابی" : "امنیت با ترکینو"}
          </button>
          
          <button 
            onClick={() => setTheme(theme === "dark" ? "light" : "dark")} 
            className="theme-toggle-btn"
            title={theme === "dark" ? "تم روز" : "تم شب"}
          >
            {theme === "dark" ? <Sun size={20} /> : <Moon size={20} />}
          </button>
        </div>

        <nav className="header-nav">
          {menuItems.map((item) => (
            <button
              key={item.id}
              onClick={() => setRoute(item.id)}
              className={`nav-link ${currentRoute === item.id ? "active" : ""}`}
            >
              {item.label}
            </button>
          ))}
        </nav>

        <div className="header-right" onClick={() => setRoute("landing-home")} style={{ cursor: "pointer" }}>
          <span className="brand-name">ترکینو</span>
          <div className="brand-logo-container">
            <svg xmlns="http://www.w3.org/2000/svg" width="32" height="30" fill="none" viewBox="0 0 48 46" className="brand-logo">
              <path fill="#6366f1" d="M25.946 44.938c-.664.845-2.021.375-2.021-.698V33.937a2.26 2.26 0 0 0-2.262-2.262H10.287c-.92 0-1.456-1.04-.92-1.788l7.48-10.471c1.07-1.497 0-3.578-1.842-3.578H1.237c-.92 0-1.456-1.04-.92-1.788L10.013.474c.214-.297.556-.474.92-.474h28.894c.92 0 1.456 1.04.92 1.788l-7.48 10.471c-1.07 1.498 0 3.579 1.842 3.579h11.377c.943 0 1.473 1.088.89 1.83L25.947 44.94z" />
            </svg>
          </div>
        </div>

        <button className="mobile-menu-toggle" onClick={() => setMobileMenuOpen(!mobileMenuOpen)}>
          {mobileMenuOpen ? <X size={24} /> : <Menu size={24} />}
        </button>
      </div>

      {mobileMenuOpen && (
        <div className="mobile-menu glass">
          {menuItems.map((item) => (
            <button
              key={item.id}
              onClick={() => {
                setRoute(item.id);
                setMobileMenuOpen(false);
              }}
              className={`mobile-nav-link ${currentRoute === item.id ? "active" : ""}`}
            >
              {item.label}
            </button>
          ))}
          <div className="mobile-menu-actions">
            <button 
              onClick={() => {
                setRoute(isLoggedIn ? "dashboard" : "client-login");
                setMobileMenuOpen(false);
              }} 
              className="btn-primary"
            >
              {isLoggedIn ? "ورود به پنل ردیابی" : "ورود کاربران"}
            </button>
          </div>
        </div>
      )}
    </header>
  );
}
