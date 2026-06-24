import { useState, useEffect } from "react";
import Login from "./components/Login";
import Dashboard from "./components/Dashboard";
import HistoryPlayback from "./components/HistoryPlayback";
import AccountSettings from "./components/AccountSettings";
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

  const [currentView, setCurrentView] = useState<"dashboard" | "history" | "settings">("dashboard");
  const [selectedDevice, setSelectedDevice] = useState<any | null>(null);
  const [isSubscriptionExpired, setIsSubscriptionExpired] = useState(false);

  // Theme state
  const [theme, setTheme] = useState<"dark" | "light">(() => {
    const saved = localStorage.getItem("theme");
    return (saved === "light" || saved === "dark") ? saved : "dark";
  });

  useEffect(() => {
    document.documentElement.setAttribute("data-theme", theme);
    localStorage.setItem("theme", theme);
  }, [theme]);

  // Set the backend base URL (API port is 5000 according to docker-compose)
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
    setCurrentView("dashboard");
    setIsSubscriptionExpired(false);
  };

  const handleLogout = () => {
    sessionStorage.removeItem("auth_token");
    sessionStorage.removeItem("user_details");
    setToken(null);
    setUser(null);
    setCurrentView("dashboard");
    setSelectedDevice(null);
    setIsSubscriptionExpired(false);
  };

  if (!token || !user) {
    return (
      <Login 
        apiBaseUrl={apiBaseUrl} 
        onLoginSuccess={handleLoginSuccess} 
        theme={theme}
        setTheme={setTheme}
      />
    );
  }

  // Subscription Expired view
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
            اعتبار یک‌ساله ردیاب‌های متصل به حساب کاربری شما به پایان رسیده است. برای فعال‌سازی مجدد و تمدید خدمات ردیابی، لطفا با پشتیبانی تماس بگیرید.
          </p>
          <button 
            onClick={handleLogout} 
            className="btn-primary" 
            style={{ 
              background: "rgba(255,255,255,0.05)", 
              border: "1px solid rgba(255,255,255,0.08)", 
              color: "#fff", 
              boxShadow: "none",
              marginTop: "10px" 
            }}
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
          onClick={() => setCurrentView("dashboard")}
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
          />
        )}

        {currentView === "settings" && (
          <AccountSettings
            apiBaseUrl={apiBaseUrl}
            token={token}
            userAccountId={user.userAccountId}
            onBack={() => setCurrentView("dashboard")}
            onSubscriptionExpired={() => setIsSubscriptionExpired(true)}
          />
        )}
      </div>
    </div>
  );
}
