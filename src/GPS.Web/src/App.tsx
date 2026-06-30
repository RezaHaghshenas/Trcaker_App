import { useState, useEffect } from "react";
import Login from "./components/Login";
import Dashboard from "./components/Dashboard";
import HistoryPlayback from "./components/HistoryPlayback";
import AccountSettings from "./components/AccountSettings";
import LandingHeader from "./components/landing/LandingHeader";
import LandingFooter from "./components/landing/LandingFooter";
import LandingHome from "./components/landing/LandingHome";
import Products from "./components/landing/Products";
import ProductDetails from "./components/landing/ProductDetails";
import AppDownloads from "./components/landing/AppDownloads";
import Agents from "./components/landing/Agents";
import SubscriptionRenew from "./components/landing/SubscriptionRenew";
import Blog from "./components/landing/Blog";
import Contact from "./components/landing/Contact";
import AdminPanel from "./components/AdminPanel";
import { Map, Settings, LogOut, AlertCircle, Sun, Moon } from "lucide-react";

interface UserDetails {
  token: string;
  userAccountId: string;
  fullName: string;
  mobileNumber: string;
  deviceId?: string;
  deviceIdentifier?: string;
}

export default function App() {
  const [token, setToken] = useState<string | null>(() => sessionStorage.getItem("auth_token"));
  const [user, setUser] = useState<UserDetails | null>(() => {
    const saved = sessionStorage.getItem("user_details");
    return saved ? JSON.parse(saved) : null;
  });

  const [route, setRoute] = useState<string>("landing-home");
  const [selectedProduct, setSelectedProduct] = useState<any | null>(null);
  
  const [currentView, setCurrentView] = useState<"dashboard" | "history" | "settings">("dashboard");
  const [selectedDevice, setSelectedDevice] = useState<any | null>(null);
  const [isSubscriptionExpired, setIsSubscriptionExpired] = useState(false);

  const [theme, setTheme] = useState<"dark" | "light">(() => {
    const saved = localStorage.getItem("theme");
    return (saved === "light" || saved === "dark") ? saved : "dark";
  });

  useEffect(() => {
    document.documentElement.setAttribute("data-theme", theme);
    localStorage.setItem("theme", theme);
  }, [theme]);

  const [apiBaseUrl] = useState(() => {
    return window.location.hostname === "localhost" 
      ? "http://localhost:5000" 
      : `${window.location.protocol}//${window.location.hostname}:5000`;
  });

  const handleLoginSuccess = (authToken: string, details: UserDetails) => {
    sessionStorage.setItem("auth_token", authToken);
    sessionStorage.setItem("user_details", JSON.stringify(details));
    setToken(authToken);
    setUser(details);
    setRoute("dashboard");
    setCurrentView("dashboard");
    setIsSubscriptionExpired(false);
  };

  const handleLogout = () => {
    sessionStorage.removeItem("auth_token");
    sessionStorage.removeItem("user_details");
    setToken(null);
    setUser(null);
    setRoute("landing-home");
    setCurrentView("dashboard");
    setSelectedDevice(null);
    setIsSubscriptionExpired(false);
  };

  // 1. Admin Portal view
  if (route === "admin-panel") {
    return <AdminPanel setRoute={setRoute} />;
  }

  // 2. Client Login view
  if (route === "client-login" && (!token || !user)) {
    return (
      <div style={{ position: "relative" }}>
        <button 
          onClick={() => setRoute("landing-home")}
          className="btn-secondary"
          style={{ position: "absolute", top: "20px", right: "20px", zIndex: 100, padding: "8px 16px", borderRadius: "8px" }}
        >
          بازگشت به سایت
        </button>
        <Login 
          apiBaseUrl={apiBaseUrl} 
          onLoginSuccess={handleLoginSuccess} 
          theme={theme}
          setTheme={setTheme}
        />
      </div>
    );
  }

  // 3. Authenticated Client Tracking Dashboard view
  if (token && user && (route === "dashboard" || route === "client-login")) {
    if (isSubscriptionExpired) {
      return (
        <div className="login-container">
          <div className="login-card glass" style={{ padding: "40px 30px", display: "flex", flexDirection: "column", alignItems: "center", gap: "20px" }}>
            <div style={{ 
              background: "rgba(239, 68, 68, 0.1)", 
              border: "1px solid rgba(239, 68, 68, 0.15)", 
              borderRadius: "50%", 
              width: "80px", 
              height: "80px", 
              display: "flex", 
              alignItems: "center", 
              justifyContent: "center", 
              color: "var(--danger)" 
            }}>
              <AlertCircle size={40} />
            </div>
            <h2 style={{ color: "var(--danger)", fontSize: "20px", fontWeight: "700" }}>اشتراک شما منقضی شده است</h2>
            <p style={{ color: "var(--text-secondary)", fontSize: "14px", lineHeight: "1.8", textAlign: "center" }}>
              اعتبار یک‌ساله ردیاب‌های متصل به حساب کاربری شما به پایان رسیده است. برای فعال‌سازی مجدد و تمدید خدمات ردیابی، لطفا با پشتیبانی تماس بگیرید یا از بخش تمدید اشتراک در سایت اقدام نمایید.
            </p>
            <button 
              onClick={() => setRoute("landing-renew")} 
              className="btn-primary" 
              style={{ width: "100%" }}
            >
              تمدید آنلاین اشتراک
            </button>
            <button 
              onClick={handleLogout} 
              className="btn-secondary" 
              style={{ width: "100%" }}
            >
              خروج از حساب کاربری
            </button>
          </div>
        </div>
      );
    }

    return (
      <div style={{ position: "relative", width: "100vw", height: "100vh", backgroundColor: "var(--bg-primary)" }}>
        {/* Floating Navigation Pill */}
        <div className="glass nav-pill">
          <button
            className={`nav-tab-btn ${currentView === "dashboard" ? "active" : ""}`}
            style={{ padding: "6px 14px", borderRadius: "20px" }}
            onClick={() => {
              setCurrentView("dashboard");
              setRoute("dashboard");
            }}
            title="نقشه ردیابی"
          >
            <Map size={16} />
            <span style={{ fontSize: "12px" }}>نقشه ردیابی</span>
          </button>

          <button
            className={`nav-tab-btn ${currentView === "settings" ? "active" : ""}`}
            style={{ padding: "6px 14px", borderRadius: "20px" }}
            onClick={() => setCurrentView("settings")}
            title="تنظیمات"
          >
            <Settings size={16} />
            <span style={{ fontSize: "12px" }}>تنظیمات</span>
          </button>

          <span style={{ width: "1px", height: "18px", background: "var(--glass-border)" }}></span>

          <button
            className="nav-tab-btn"
            style={{ padding: "6px 10px", borderRadius: "20px", border: "none", color: "var(--text-secondary)" }}
            onClick={() => setTheme(theme === "dark" ? "light" : "dark")}
            title={theme === "dark" ? "تم روز" : "تم شب"}
          >
            {theme === "dark" ? <Sun size={16} /> : <Moon size={16} />}
          </button>

          <span style={{ width: "1px", height: "18px", background: "var(--glass-border)" }}></span>

          <button
            className="logout-button"
            style={{ padding: "6px 10px", borderRadius: "20px", border: "none" }}
            onClick={handleLogout}
            title="خروج"
          >
            <LogOut size={16} />
          </button>
        </div>

        {/* Main View Router */}
        <div className={`main-content-view ${currentView === "settings" ? "settings-view" : ""}`}>
          {currentView === "dashboard" && (
            <Dashboard
              apiBaseUrl={apiBaseUrl}
              token={token}
              theme={theme}
              onSelectHistory={(device) => {
                setSelectedDevice(device);
                setCurrentView("history");
              }}
              onSubscriptionExpired={() => setIsSubscriptionExpired(true)}
              onUnauthorized={handleLogout}
            />
          )}

          {currentView === "history" && selectedDevice && (
            <HistoryPlayback
              apiBaseUrl={apiBaseUrl}
              token={token}
              device={selectedDevice}
              theme={theme}
              onBack={() => {
                setCurrentView("dashboard");
                setSelectedDevice(null);
              }}
              onSubscriptionExpired={() => setIsSubscriptionExpired(true)}
              onUnauthorized={handleLogout}
            />
          )}

          {currentView === "settings" && (
            <AccountSettings
              apiBaseUrl={apiBaseUrl}
              token={token}
              userAccountId={user.userAccountId}
              onBack={() => setCurrentView("dashboard")}
              onSubscriptionExpired={() => setIsSubscriptionExpired(true)}
              onUnauthorized={handleLogout}
            />
          )}
        </div>
      </div>
    );
  }

  // 4. Default Guest/Landing views
  return (
    <div className="landing-layout" style={{ display: "flex", flexDirection: "column", height: "100vh" }}>
      <LandingHeader 
        currentRoute={route} 
        setRoute={setRoute} 
        theme={theme} 
        setTheme={setTheme} 
        isLoggedIn={!!token}
      />
      
      <main style={{ flex: 1, padding: "90px 20px 40px", maxWidth: "1200px", width: "100%", margin: "0 auto" }}>
        {route === "landing-home" && <LandingHome setRoute={setRoute} />}
        {route === "landing-products" && <Products setRoute={setRoute} setSelectedProduct={setSelectedProduct} />}
        {route === "landing-product-details" && <ProductDetails product={selectedProduct} setRoute={setRoute} />}
        {route === "landing-apps" && <AppDownloads />}
        {route === "landing-agents" && <Agents />}
        {route === "landing-renew" && <SubscriptionRenew />}
        {route === "landing-blog" && <Blog />}
        {route === "landing-contact" && <Contact />}
      </main>

      <LandingFooter setRoute={setRoute} />
    </div>
  );
}

