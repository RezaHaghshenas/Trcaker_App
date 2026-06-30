import React, { useState, useEffect } from "react";
import { Lock, Key, Shield, Sun, Moon, ArrowRight } from "lucide-react";

interface LoginProps {
  apiBaseUrl: string;
  onLoginSuccess: (token: string, user: any) => void;
  theme: "dark" | "light";
  setTheme: (theme: "dark" | "light") => void;
}

export default function Login({ apiBaseUrl, onLoginSuccess, theme, setTheme }: LoginProps) {
  const [activeTab, setActiveTab] = useState<"password" | "otp" | "forgot">("password");
  const [deviceIdentifier, setDeviceIdentifier] = useState("");
  const [password, setPassword] = useState("");
  const [otpCode, setOtpCode] = useState("");
  const [otpStep, setOtpStep] = useState<"request" | "verify">("request");
  
  // Forgot password states
  const [forgotStep, setForgotStep] = useState<"request" | "verify">("request");
  const [newPassword, setNewPassword] = useState("");

  // Cooldown / Rate limiting state
  const [cooldown, setCooldown] = useState(0);

  const [error, setError] = useState("");
  const [successMessage, setSuccessMessage] = useState("");
  const [loading, setLoading] = useState(false);

  // Initialize and check active cooldowns when tab or device identifier changes
  useEffect(() => {
    setError("");
    setSuccessMessage("");
    if (deviceIdentifier.trim()) {
      const type = activeTab === "forgot" ? "reset" : "login";
      const remaining = getRemainingCooldown(type, deviceIdentifier.trim());
      setCooldown(remaining);
    } else {
      setCooldown(0);
    }
  }, [activeTab, deviceIdentifier]);

  // Countdown timer effect
  useEffect(() => {
    if (cooldown <= 0) return;
    const interval = setInterval(() => {
      setCooldown(c => c - 1);
    }, 1000);
    return () => clearInterval(interval);
  }, [cooldown]);

  const getRemainingCooldown = (type: "login" | "reset", devId: string) => {
    try {
      const dataStr = localStorage.getItem(`otp_cooldown_${type}_${devId}`);
      if (!dataStr) return 0;
      const data = JSON.parse(dataStr);
      const remaining = Math.ceil((data.expiresAt - Date.now()) / 1000);
      return remaining > 0 ? remaining : 0;
    } catch {
      return 0;
    }
  };

  const startCooldownTracker = (type: "login" | "reset", devId: string) => {
    try {
      const dataStr = localStorage.getItem(`otp_cooldown_${type}_${devId}`);
      let count = 0;
      if (dataStr) {
        const prev = JSON.parse(dataStr);
        // If the last request was in the last 15 minutes, increment count
        if (Date.now() - prev.expiresAt < 15 * 60 * 1000) {
          count = prev.count;
        }
      }
      
      const newCount = count + 1;
      let duration = 60; // 1st time: 60s
      if (newCount === 2) duration = 180; // 2nd time: 3 minutes
      else if (newCount >= 3) duration = 900; // 3rd time+: 15 minutes
      
      const expiresAt = Date.now() + duration * 1000;
      localStorage.setItem(`otp_cooldown_${type}_${devId}`, JSON.stringify({ count: newCount, expiresAt }));
      setCooldown(duration);
    } catch (e) {
      console.error(e);
    }
  };

  const handlePasswordLogin = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!deviceIdentifier || !password) {
      setError("لطفاً تمام فیلدها را پر کنید.");
      return;
    }

    setLoading(true);
    setError("");

    try {
      const response = await fetch(`${apiBaseUrl}/api/auth/login/password`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ 
          deviceIdentifier: deviceIdentifier.trim(), 
          password: password.trim() 
        }),
      });

      if (!response.ok) {
        throw new Error("شناسه دستگاه یا رمز عبور اشتباه است.");
      }

      const data = await response.json();
      onLoginSuccess(data.sessionToken, data);
    } catch (err: any) {
      setError(err.message || "خطا در برقراری ارتباط با سرور");
    } finally {
      setLoading(false);
    }
  };

  const handleRequestOtp = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!deviceIdentifier) {
      setError("لطفاً شناسه دستگاه را وارد کنید.");
      return;
    }

    if (cooldown > 0) {
      setError(`لطفاً قبل از درخواست مجدد، ${cooldown} ثانیه صبر کنید.`);
      return;
    }

    setLoading(true);
    setError("");

    try {
      const response = await fetch(`${apiBaseUrl}/api/auth/login/otp/request`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ deviceIdentifier: deviceIdentifier.trim() }),
      });

      if (response.status === 204 || response.ok) {
        setOtpStep("verify");
        setSuccessMessage("کد تایید با موفقیت ارسال شد.");
        startCooldownTracker("login", deviceIdentifier.trim());
      } else {
        const errorData = await response.json().catch(() => ({}));
        throw new Error(errorData.Message || errorData.message || "خطا در ارسال کد تایید. احتمالاً دستگاه وجود ندارد یا غیرفعال است.");
      }
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleVerifyOtp = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!otpCode) {
      setError("لطفاً کد تایید را وارد کنید.");
      return;
    }

    setLoading(true);
    setError("");

    try {
      const response = await fetch(`${apiBaseUrl}/api/auth/login/otp/verify`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ 
          deviceIdentifier: deviceIdentifier.trim(), 
          code: otpCode.trim() 
        }),
      });

      if (!response.ok) {
        throw new Error("کد تایید وارد شده نامعتبر یا منقضی شده است.");
      }

      const data = await response.json();
      onLoginSuccess(data.sessionToken, data);
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleRequestResetOtp = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!deviceIdentifier) {
      setError("لطفاً شناسه دستگاه را وارد کنید.");
      return;
    }

    if (cooldown > 0) {
      setError(`لطفاً قبل از درخواست مجدد، ${cooldown} ثانیه صبر کنید.`);
      return;
    }

    setLoading(true);
    setError("");

    try {
      const response = await fetch(`${apiBaseUrl}/api/auth/password/reset/request`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ deviceIdentifier: deviceIdentifier.trim() }),
      });

      if (response.status === 204 || response.ok) {
        setForgotStep("verify");
        setSuccessMessage("کد بازیابی رمز عبور پیامک شد.");
        startCooldownTracker("reset", deviceIdentifier.trim());
      } else {
        const errorData = await response.json().catch(() => ({}));
        throw new Error(errorData.Message || errorData.message || "خطا در ارسال کد بازیابی. لطفاً مجدداً بررسی کنید.");
      }
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleResetPassword = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!otpCode || !newPassword) {
      setError("لطفاً کد تایید و رمز عبور جدید را وارد کنید.");
      return;
    }

    if (newPassword.length < 8) {
      setError("رمز عبور جدید باید حداقل ۸ کاراکتر باشد.");
      return;
    }

    setLoading(true);
    setError("");

    try {
      const response = await fetch(`${apiBaseUrl}/api/auth/password/reset`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ 
          deviceIdentifier: deviceIdentifier.trim(), 
          code: otpCode.trim(), 
          newPassword: newPassword.trim() 
        }),
      });

      if (response.status === 204 || response.ok) {
        setSuccessMessage("رمز عبور با موفقیت بازنشانی شد. اکنون می‌توانید وارد شوید.");
        setActiveTab("password");
        setPassword("");
        setOtpCode("");
        setNewPassword("");
        setForgotStep("request");
      } else {
        const errorData = await response.json().catch(() => ({}));
        throw new Error(errorData.Message || errorData.message || "کد تایید اشتباه یا منقضی شده است.");
      }
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const formatCooldown = (seconds: number) => {
    if (seconds <= 0) return "";
    const m = Math.floor(seconds / 60);
    const s = seconds % 60;
    return m > 0 ? `${m} دقیقه و ${s} ثانیه` : `${s} ثانیه`;
  };

  return (
    <div className="login-container">
      <div className="login-card glass" style={{ position: "relative" }}>
        
        {/* Day/Night Theme Toggler */}
        <button
          type="button"
          onClick={() => setTheme(theme === "dark" ? "light" : "dark")}
          style={{
            position: "absolute",
            top: "20px",
            right: "20px",
            background: "none",
            border: "none",
            color: "var(--text-secondary)",
            cursor: "pointer",
            padding: "5px",
            borderRadius: "50%",
            transition: "color 0.3s"
          }}
          title={theme === "dark" ? "تم روز" : "تم شب"}
        >
          {theme === "dark" ? <Sun size={20} /> : <Moon size={20} />}
        </button>

        <div className="login-header">
          <h2>سامانه ردیابی خودرو</h2>
          <p>
            {activeTab === "forgot" 
              ? "بازیابی رمز عبور حساب کاربری" 
              : "برای دسترسی به پنل ردیابی وارد حساب خود شوید"}
          </p>
        </div>

        {activeTab !== "forgot" && (
          <div className="auth-tabs" style={{ direction: "rtl" }}>
            <button
              className={`auth-tab ${activeTab === "password" ? "active" : ""}`}
              onClick={() => {
                setActiveTab("password");
                setError("");
                setSuccessMessage("");
              }}
            >
              ورود با رمز عبور
            </button>
            <button
              className={`auth-tab ${activeTab === "otp" ? "active" : ""}`}
              onClick={() => {
                setActiveTab("otp");
                setError("");
                setSuccessMessage("");
                setOtpStep("request");
              }}
            >
              ورود با کد تایید (OTP)
            </button>
          </div>
        )}

        {error && (
          <div style={{ background: "rgba(239, 68, 68, 0.08)", color: "var(--danger)", border: "1px solid rgba(239, 68, 68, 0.15)", padding: "10px", borderRadius: "8px", fontSize: "13px", marginBottom: "15px", textAlign: "right" }}>
            {error}
          </div>
        )}

        {successMessage && (
          <div style={{ background: "rgba(16, 185, 129, 0.08)", color: "var(--success)", border: "1px solid rgba(16, 185, 129, 0.15)", padding: "10px", borderRadius: "8px", fontSize: "13px", marginBottom: "15px", textAlign: "right" }}>
            {successMessage}
          </div>
        )}

        {activeTab === "password" && (
          <form onSubmit={handlePasswordLogin}>
            <div className="form-group">
              <label>شناسه دستگاه (Device Identifier)</label>
              <div className="form-input-wrapper">
                <Shield className="form-input-icon" size={18} />
                <input
                  type="text"
                  className="form-input"
                  value={deviceIdentifier}
                  onChange={(e) => setDeviceIdentifier(e.target.value)}
                  placeholder="مثال: pride_1403"
                  required
                />
              </div>
            </div>

            <div className="form-group">
              <label>رمز عبور</label>
              <div className="form-input-wrapper">
                <Lock className="form-input-icon" size={18} />
                <input
                  type="password"
                  className="form-input"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  placeholder="••••••••"
                  required
                />
              </div>
            </div>

            <button type="submit" className="btn-primary" disabled={loading}>
              {loading ? "در حال ورود..." : "ورود به سامانه"}
            </button>

            <div style={{ marginTop: "15px", display: "flex", justifyContent: "right" }}>
              <button
                type="button"
                style={{
                  background: "none",
                  border: "none",
                  color: "var(--accent-color)",
                  cursor: "pointer",
                  fontSize: "13px",
                  fontWeight: "500",
                }}
                onClick={() => {
                  setActiveTab("forgot");
                  setForgotStep("request");
                  setError("");
                  setSuccessMessage("");
                }}
              >
                رمز عبور خود را فراموش کرده‌اید؟
              </button>
            </div>
          </form>
        )}

        {activeTab === "otp" && (
          <form onSubmit={otpStep === "request" ? handleRequestOtp : handleVerifyOtp}>
            <div className="form-group">
              <label>شناسه دستگاه (Device Identifier)</label>
              <div className="form-input-wrapper">
                <Shield className="form-input-icon" size={18} />
                <input
                  type="text"
                  className="form-input"
                  value={deviceIdentifier}
                  onChange={(e) => setDeviceIdentifier(e.target.value)}
                  placeholder="مثال: pride_1403"
                  disabled={otpStep === "verify"}
                  required
                />
              </div>
            </div>

            {otpStep === "verify" && (
              <div className="form-group">
                <label>کد تایید ارسال شده</label>
                <div className="form-input-wrapper">
                  <Key className="form-input-icon" size={18} />
                  <input
                    type="text"
                    className="form-input"
                    value={otpCode}
                    onChange={(e) => setOtpCode(e.target.value)}
                    placeholder="کد ۶ رقمی"
                    required
                  />
                </div>
              </div>
            )}

            <button 
              type="submit" 
              className="btn-primary" 
              disabled={loading || (otpStep === "request" && cooldown > 0)}
            >
              {loading
                ? "لطفاً منتظر بمانید..."
                : otpStep === "request"
                ? (cooldown > 0 ? `درخواست مجدد بعد از ${formatCooldown(cooldown)}` : "ارسال کد تایید")
                : "تایید و ورود"}
            </button>

            {otpStep === "verify" && (
              <div style={{ display: "flex", justifyContent: "space-between", marginTop: "15px", direction: "rtl" }}>
                <button
                  type="button"
                  style={{
                    background: "none",
                    border: "none",
                    color: "var(--text-secondary)",
                    cursor: "pointer",
                    fontSize: "13px",
                  }}
                  onClick={() => {
                    setOtpStep("request");
                    setOtpCode("");
                  }}
                >
                  تغییر شناسه دستگاه
                </button>

                {cooldown > 0 ? (
                  <span style={{ fontSize: "12px", color: "var(--text-secondary)" }}>
                    ارسال مجدد در: {formatCooldown(cooldown)}
                  </span>
                ) : (
                  <button
                    type="button"
                    style={{
                      background: "none",
                      border: "none",
                      color: "var(--accent-color)",
                      cursor: "pointer",
                      fontSize: "13px",
                      fontWeight: "500"
                    }}
                    onClick={handleRequestOtp}
                  >
                    ارسال مجدد کد
                  </button>
                )}
              </div>
            )}
          </form>
        )}

        {activeTab === "forgot" && (
          <form onSubmit={forgotStep === "request" ? handleRequestResetOtp : handleResetPassword}>
            <div className="form-group">
              <label>شناسه دستگاه (Device Identifier)</label>
              <div className="form-input-wrapper">
                <Shield className="form-input-icon" size={18} />
                <input
                  type="text"
                  className="form-input"
                  value={deviceIdentifier}
                  onChange={(e) => setDeviceIdentifier(e.target.value)}
                  placeholder="مثال: pride_1403"
                  disabled={forgotStep === "verify"}
                  required
                />
              </div>
            </div>

            {forgotStep === "verify" && (
              <>
                <div className="form-group">
                  <label>کد تایید پیامک شده</label>
                  <div className="form-input-wrapper">
                    <Key className="form-input-icon" size={18} />
                    <input
                      type="text"
                      className="form-input"
                      value={otpCode}
                      onChange={(e) => setOtpCode(e.target.value)}
                      placeholder="کد ۶ رقمی"
                      required
                    />
                  </div>
                </div>

                <div className="form-group">
                  <label>رمز عبور جدید</label>
                  <div className="form-input-wrapper">
                    <Lock className="form-input-icon" size={18} />
                    <input
                      type="password"
                      className="form-input"
                      value={newPassword}
                      onChange={(e) => setNewPassword(e.target.value)}
                      placeholder="حداقل ۸ کاراکتر"
                      required
                    />
                  </div>
                </div>
              </>
            )}

            <button 
              type="submit" 
              className="btn-primary" 
              disabled={loading || (forgotStep === "request" && cooldown > 0)}
            >
              {loading
                ? "لطفاً منتظر بمانید..."
                : forgotStep === "request"
                ? (cooldown > 0 ? `درخواست مجدد بعد از ${formatCooldown(cooldown)}` : "ارسال کد بازیابی")
                : "تغییر رمز عبور"}
            </button>

            <div style={{ display: "flex", justifyContent: "space-between", marginTop: "15px", direction: "rtl" }}>
              <button
                type="button"
                style={{
                  background: "none",
                  border: "none",
                  color: "var(--accent-color)",
                  cursor: "pointer",
                  fontSize: "13px",
                  display: "flex",
                  alignItems: "center",
                  gap: "4px"
                }}
                onClick={() => {
                  setActiveTab("password");
                  setError("");
                  setSuccessMessage("");
                }}
              >
                <ArrowRight size={14} />
                بازگشت به ورود
              </button>

              {forgotStep === "verify" && (
                cooldown > 0 ? (
                  <span style={{ fontSize: "12px", color: "var(--text-secondary)" }}>
                    ارسال مجدد در: {formatCooldown(cooldown)}
                  </span>
                ) : (
                  <button
                    type="button"
                    style={{
                      background: "none",
                      border: "none",
                      color: "var(--accent-color)",
                      cursor: "pointer",
                      fontSize: "13px",
                      fontWeight: "500"
                    }}
                    onClick={handleRequestResetOtp}
                  >
                    ارسال مجدد کد
                  </button>
                )
              )}
            </div>
          </form>
        )}

      </div>
    </div>
  );
}
