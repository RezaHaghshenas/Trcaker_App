import React, { useState, useEffect } from "react";
import { User, Shield, Phone, Key, Check, Cpu } from "lucide-react";

interface AccountSettingsProps {
  apiBaseUrl: string;
  token: string;
  userAccountId: string;
  onBack: () => void;
  onSubscriptionExpired?: () => void;
  onUnauthorized?: () => void;
}

export default function AccountSettings({ 
  apiBaseUrl, 
  token, 
  userAccountId, 
  onBack,
  onSubscriptionExpired,
  onUnauthorized
}: AccountSettingsProps) {
  // Profile state
  const [fullName, setFullName] = useState("");
  const [email, setEmail] = useState("");
  
  // Password change state
  const [currentPassword, setCurrentPassword] = useState("");
  const [newPassword, setNewPassword] = useState("");
  
  // Mobile change state
  const [newMobileNumber, setNewMobileNumber] = useState("");
  const [otpCode, setOtpCode] = useState("");
  const [otpStep, setOtpStep] = useState<"request" | "verify">("request");

  // New Device registration state
  const [newDevId, setNewDevId] = useState("");
  const [newDevPassword, setNewDevPassword] = useState("");
  const [newDevMobile, setNewDevMobile] = useState("");
  const [newDevImei, setNewDevImei] = useState("");

  // MapTiler API Key config
  const [mapTilerKey, setMapTilerKey] = useState(localStorage.getItem("MAPTILER_API_KEY") || "");
  const [mapTilerSaved, setMapTilerSaved] = useState(false);

  // Layout state
  const [activeSection, setActiveSection] = useState<"profile" | "device" | "password" | "mobile" | "map">("profile");

  const [message, setMessage] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  // Load user details
  useEffect(() => {
    const loadProfile = async () => {
      try {
        const response = await fetch(`${apiBaseUrl}/api/app/profile?sessionToken=${token}`);
        
        if (response.status === 401) {
          onUnauthorized?.();
          return;
        }

        if (response.status === 403) {
          const errData = await response.json().catch(() => ({}));
          if (errData.error === "SubscriptionExpired") {
            onSubscriptionExpired?.();
            return;
          }
        }

        if (response.ok) {
          const data = await response.json();
          setFullName(data.fullName || "");
          setEmail(data.email || "");
        }
      } catch (err) {
        console.error("Failed to load profile", err);
      }
    };
    loadProfile();
  }, [apiBaseUrl, token, onSubscriptionExpired, onUnauthorized]);

  const handleUpdateProfile = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setMessage("");
    setError("");

    try {
      const response = await fetch(`${apiBaseUrl}/api/user-accounts/${userAccountId}`, {
        method: "PUT",
        headers: { 
          "Content-Type": "application/json",
          "Authorization": `Bearer ${token}`
        },
        body: JSON.stringify({ fullName, email }),
      });

      if (response.status === 403) {
        const errData = await response.json().catch(() => ({}));
        if (errData.error === "SubscriptionExpired") {
          onSubscriptionExpired?.();
          return;
        }
      }

      if (!response.ok) throw new Error("خطا در بروزرسانی اطلاعات کاربری");
      
      setMessage("اطلاعات کاربری با موفقیت بروزرسانی شد.");
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleChangePassword = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!currentPassword || !newPassword) {
      setError("لطفاً رمزهای عبور را وارد کنید.");
      return;
    }

    setLoading(true);
    setMessage("");
    setError("");

    try {
      const response = await fetch(`${apiBaseUrl}/api/auth/password/change`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ sessionToken: token, currentPassword, newPassword }),
      });

      if (response.status !== 204 && !response.ok) throw new Error("رمز عبور فعلی اشتباه است.");
      
      setMessage("رمز عبور با موفقیت تغییر کرد.");
      setCurrentPassword("");
      setNewPassword("");
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleRequestMobileChange = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!newMobileNumber) {
      setError("شماره موبایل جدید را وارد کنید.");
      return;
    }

    setLoading(true);
    setMessage("");
    setError("");

    try {
      const response = await fetch(`${apiBaseUrl}/api/auth/mobile-number/change/request`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ sessionToken: token, newMobileNumber }),
      });

      if (response.status === 204 || response.ok) {
        setOtpStep("verify");
        setMessage("کد تایید به شماره جدید ارسال شد.");
      } else {
        throw new Error("خطا در ارسال کد تایید شماره جدید");
      }
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleVerifyMobileChange = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!otpCode) {
      setError("کد تایید را وارد کنید.");
      return;
    }

    setLoading(true);
    setMessage("");
    setError("");

    try {
      const response = await fetch(`${apiBaseUrl}/api/auth/mobile-number/change`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ sessionToken: token, code: otpCode }),
      });

      if (response.status !== 204 && !response.ok) throw new Error("کد تایید اشتباه است.");
      
      setMessage("شماره موبایل شما با موفقیت تغییر کرد.");
      setOtpStep("request");
      setNewMobileNumber("");
      setOtpCode("");
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleRegisterDevice = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!newDevId || !newDevPassword || !newDevMobile) {
      setError("لطفاً فیلدهای اجباری ردیاب را پر کنید.");
      return;
    }

    setLoading(true);
    setMessage("");
    setError("");

    try {
      const response = await fetch(`${apiBaseUrl}/api/devices`, {
        method: "POST",
        headers: { 
          "Content-Type": "application/json",
          "Authorization": `Bearer ${token}`
        },
        body: JSON.stringify({
          userAccountId,
          deviceIdentifier: newDevId,
          password: newDevPassword,
          simCardMobileNumber: newDevMobile,
          imei: newDevImei || null
        }),
      });

      if (response.status === 403) {
        const errData = await response.json().catch(() => ({}));
        if (errData.error === "SubscriptionExpired") {
          onSubscriptionExpired?.();
          return;
        }
      }

      if (!response.ok) {
        const errText = await response.text();
        throw new Error(errText || "خطا در ثبت ردیاب جدید. شناسه یا شماره سیم‌کارت تکراری است.");
      }

      setMessage("ردیاب جدید با موفقیت ثبت و فعال شد.");
      setNewDevId("");
      setNewDevPassword("");
      setNewDevMobile("");
      setNewDevImei("");
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleSaveMapTilerKey = (e: React.FormEvent) => {
    e.preventDefault();
    localStorage.setItem("MAPTILER_API_KEY", mapTilerKey.trim());
    setMapTilerSaved(true);
    setTimeout(() => setMapTilerSaved(false), 3000);
  };

  return (
    <div className="settings-container" style={{ animation: "fadeIn 0.5s ease-out" }}>
      <div style={{ display: "flex", justifyContent: "space-between", alignItems: "center", marginBottom: "15px" }}>
        <button 
          onClick={onBack} 
          className="btn-primary" 
          style={{ width: "auto", padding: "8px 16px", background: "var(--glass-bg)", border: "1px solid var(--glass-border)", color: "var(--text-primary)", boxShadow: "none" }}
        >
          بازگشت به نقشه
        </button>
        <h2 style={{ fontSize: "22px", fontWeight: "700", color: "var(--text-primary)" }}>تنظیمات حساب کاربری</h2>
      </div>

      {message && (
        <div style={{ background: "rgba(16, 185, 129, 0.1)", color: "var(--success)", border: "1px solid rgba(16, 185, 129, 0.2)", padding: "12px", borderRadius: "10px", textAlign: "right", fontSize: "14px" }}>
          {message}
        </div>
      )}

      {error && (
        <div style={{ background: "rgba(239, 68, 68, 0.1)", color: "var(--danger)", border: "1px solid rgba(239, 68, 68, 0.2)", padding: "12px", borderRadius: "10px", textAlign: "right", fontSize: "14px" }}>
          {error}
        </div>
      )}

      <div className="settings-tab-layout" style={{ direction: "rtl" }}>
        {/* Sidebar */}
        <div className="settings-sidebar">
          <button 
            className={`settings-sidebar-btn ${activeSection === "profile" ? "active" : ""}`}
            onClick={() => { setActiveSection("profile"); setError(""); setMessage(""); }}
          >
            <User size={18} />
            اطلاعات کاربری
          </button>
          
          <button 
            className={`settings-sidebar-btn ${activeSection === "device" ? "active" : ""}`}
            onClick={() => { setActiveSection("device"); setError(""); setMessage(""); }}
          >
            <Cpu size={18} />
            ثبت ردیاب جدید
          </button>

          <button 
            className={`settings-sidebar-btn ${activeSection === "password" ? "active" : ""}`}
            onClick={() => { setActiveSection("password"); setError(""); setMessage(""); }}
          >
            <Shield size={18} />
            تغییر رمز عبور
          </button>

          <button 
            className={`settings-sidebar-btn ${activeSection === "mobile" ? "active" : ""}`}
            onClick={() => { setActiveSection("mobile"); setError(""); setMessage(""); }}
          >
            <Phone size={18} />
            تغییر شماره همراه
          </button>

          <button 
            className={`settings-sidebar-btn ${activeSection === "map" ? "active" : ""}`}
            onClick={() => { setActiveSection("map"); setError(""); setMessage(""); }}
          >
            <Key size={18} />
            تنظیمات نقشه
          </button>
        </div>

        {/* Content Pane */}
        <div className="settings-content-pane">
          {activeSection === "profile" && (
            <div className="settings-card glass" style={{ animation: "fadeIn 0.3s ease" }}>
              <h3 style={{ display: "flex", alignItems: "center", gap: "8px" }}>
                <User size={20} style={{ color: "var(--accent-color)" }} />
                اطلاعات کاربری
              </h3>
              <form onSubmit={handleUpdateProfile}>
                <div className="form-group">
                  <label>نام و نام خانوادگی</label>
                  <input 
                    type="text" 
                    className="form-input" 
                    style={{ direction: "rtl", padding: "12px 14px" }}
                    value={fullName}
                    onChange={e => setFullName(e.target.value)}
                  />
                </div>
                <div className="form-group">
                  <label>آدرس ایمیل</label>
                  <input 
                    type="email" 
                    className="form-input" 
                    style={{ padding: "12px 14px" }}
                    value={email}
                    onChange={e => setEmail(e.target.value)}
                  />
                </div>
                <button type="submit" className="btn-primary" disabled={loading} style={{ marginTop: "10px" }}>ذخیره تغییرات</button>
              </form>
            </div>
          )}

          {activeSection === "device" && (
            <div className="settings-card glass" style={{ animation: "fadeIn 0.3s ease" }}>
              <h3 style={{ display: "flex", alignItems: "center", gap: "8px" }}>
                <Cpu size={20} style={{ color: "var(--accent-color)" }} />
                ثبت ردیاب جدید
              </h3>
              <form onSubmit={handleRegisterDevice}>
                <div className="form-group">
                  <label>شناسه دستگاه (منحصر به فرد - انگلیسی)</label>
                  <input 
                    type="text" 
                    className="form-input" 
                    value={newDevId}
                    onChange={e => setNewDevId(e.target.value)}
                    placeholder="مثال: pride_1403"
                  />
                </div>
                <div className="form-group">
                  <label>رمز عبور دستگاه (برای احراز ردیاب)</label>
                  <input 
                    type="password" 
                    className="form-input" 
                    value={newDevPassword}
                    onChange={e => setNewDevPassword(e.target.value)}
                    placeholder="رمز عبور ردیاب"
                  />
                </div>
                <div className="form-group">
                  <label>شماره سیم‌کارت ردیاب</label>
                  <input 
                    type="text" 
                    className="form-input" 
                    value={newDevMobile}
                    onChange={e => setNewDevMobile(e.target.value)}
                    placeholder="09301234567"
                  />
                </div>
                <div className="form-group">
                  <label>کد IMEI (اختیاری)</label>
                  <input 
                    type="text" 
                    className="form-input" 
                    value={newDevImei}
                    onChange={e => setNewDevImei(e.target.value)}
                    placeholder="شناسه ۱۵ رقمی IMEI"
                  />
                </div>
                <button type="submit" className="btn-primary" disabled={loading} style={{ marginTop: "10px" }}>ثبت و فعال‌سازی ردیاب</button>
              </form>
            </div>
          )}

          {activeSection === "password" && (
            <div className="settings-card glass" style={{ animation: "fadeIn 0.3s ease" }}>
              <h3 style={{ display: "flex", alignItems: "center", gap: "8px" }}>
                <Shield size={20} style={{ color: "var(--accent-color)" }} />
                تغییر رمز عبور
              </h3>
              <form onSubmit={handleChangePassword}>
                <div className="form-group">
                  <label>رمز عبور فعلی</label>
                  <input 
                    type="password" 
                    className="form-input" 
                    value={currentPassword}
                    onChange={e => setCurrentPassword(e.target.value)}
                    placeholder="••••••••"
                  />
                </div>
                <div className="form-group">
                  <label>رمز عبور جدید</label>
                  <input 
                    type="password" 
                    className="form-input" 
                    value={newPassword}
                    onChange={e => setNewPassword(e.target.value)}
                    placeholder="رمز عبور جدید"
                  />
                </div>
                <button type="submit" className="btn-primary" disabled={loading} style={{ marginTop: "10px" }}>بروزرسانی رمز عبور</button>
              </form>
            </div>
          )}

          {activeSection === "mobile" && (
            <div className="settings-card glass" style={{ animation: "fadeIn 0.3s ease" }}>
              <h3 style={{ display: "flex", alignItems: "center", gap: "8px" }}>
                <Phone size={20} style={{ color: "var(--accent-color)" }} />
                تغییر شماره همراه
              </h3>
              <form onSubmit={otpStep === "request" ? handleRequestMobileChange : handleVerifyMobileChange}>
                {otpStep === "request" ? (
                  <div className="form-group">
                    <label>شماره موبایل جدید</label>
                    <input 
                      type="text" 
                      className="form-input" 
                      value={newMobileNumber}
                      onChange={e => setNewMobileNumber(e.target.value)}
                      placeholder="09123456789"
                    />
                  </div>
                ) : (
                  <div className="form-group">
                    <label>کد تایید پیامک شده</label>
                    <input 
                      type="text" 
                      className="form-input" 
                      value={otpCode}
                      onChange={e => setOtpCode(e.target.value)}
                      placeholder="کد ۶ رقمی"
                    />
                  </div>
                )}
                <button type="submit" className="btn-primary" disabled={loading} style={{ marginTop: "10px" }}>
                  {otpStep === "request" ? "درخواست کد تایید" : "تایید شماره جدید"}
                </button>
              </form>
            </div>
          )}

          {activeSection === "map" && (
            <div className="settings-card glass" style={{ animation: "fadeIn 0.3s ease" }}>
              <h3 style={{ display: "flex", alignItems: "center", gap: "8px" }}>
                <Key size={20} style={{ color: "var(--accent-color)" }} />
                تنظیمات نقشه (MapTiler)
              </h3>
              <form onSubmit={handleSaveMapTilerKey}>
                <div className="form-group">
                  <label>کلید دسترسی (MapTiler API Key)</label>
                  <input 
                    type="text" 
                    className="form-input" 
                    value={mapTilerKey}
                    onChange={e => setMapTilerKey(e.target.value)}
                    placeholder="کلید کاربری شما"
                  />
                </div>
                <button type="submit" className="btn-primary" style={{ background: mapTilerSaved ? "var(--success)" : "var(--accent-color)", marginTop: "10px" }}>
                  {mapTilerSaved ? (
                    <span style={{ display: "flex", alignItems: "center", justifyContent: "center", gap: "6px" }}>
                      <Check size={16} /> ذخیره شد!
                    </span>
                  ) : "ذخیره تنظیمات نقشه"}
                </button>
              </form>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
