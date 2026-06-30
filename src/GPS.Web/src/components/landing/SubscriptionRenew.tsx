import { AlertCircle, Search, ShieldCheck } from "lucide-react";
import { useState } from "react";

export default function SubscriptionRenew() {
  const [imei, setImei] = useState<string>("");
  const [deviceInfo, setDeviceInfo] = useState<any | null>(null);
  const [searchError, setSearchError] = useState<string | null>(null);
  const [selectedPlan, setSelectedPlan] = useState<number>(1);
  const [checkoutStep, setCheckoutStep] = useState<"search" | "plan" | "payment" | "success">("search");

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    setSearchError(null);
    setDeviceInfo(null);

    // IMEI is typically 15 digits
    const cleanedImei = imei.trim();
    if (!/^\d{15}$/.test(cleanedImei)) {
      setSearchError("لطفاً یک کد IMEI معتبر ۱۵ رقمی وارد نمایید.");
      return;
    }

    // Simulate search success
    setTimeout(() => {
      setDeviceInfo({
        imei: cleanedImei,
        model: "Trackino T100",
        status: "منقضی شده",
        expiryDate: "۱۴۰۴/۱۲/۲۰",
        ownerName: "رضا حق‌شناس"
      });
      setCheckoutStep("plan");
    }, 800);
  };

  const handlePayment = () => {
    setCheckoutStep("payment");
    // Simulate successful transaction redirect
    setTimeout(() => {
      setCheckoutStep("success");
      // Add the device to our session storage mockup so if they log in it shows as active/renewed.
      const mockDb = JSON.parse(localStorage.getItem("admin_devices") || "[]");
      const updatedDb = mockDb.map((d: any) => {
        if (d.imei === imei) {
          return { ...d, expiryDate: "۱۴۰۶/۱۲/۲۰", status: "فعال" };
        }
        return d;
      });
      localStorage.setItem("admin_devices", JSON.stringify(updatedDb));
    }, 2000);
  };

  return (
    <div className="landing-renew-page">
      <div className="section-title">
        <h2>تمدید اشتراک سالانه ردیاب</h2>
        <p>استعلام آنلاین زمان اعتبار سیم‌کارت و سرور ردیاب ترکینو و تمدید آنلاین خدمات</p>
      </div>

      <div className="renew-flow-container glass">
        {checkoutStep === "search" && (
          <div className="renew-step-search">
            <h3 style={{ marginBottom: "15px", color: "var(--text-primary)" }}>استعلام شماره IMEI دستگاه</h3>
            <p style={{ color: "var(--text-secondary)", fontSize: "14px", lineHeight: "1.8", marginBottom: "20px" }}>
              کد ۱۵ رقمی IMEI دستگاه ردیاب خود را وارد نمایید. این کد معمولاً روی جعبه دستگاه، برچسب پشت ردیاب یا در صفحه تنظیمات پنل کاربری نوشته شده است.
            </p>
            <form onSubmit={handleSearch} className="imei-search-form">
              <div className="form-input-wrapper">
                <input 
                  type="text" 
                  maxLength={15} 
                  placeholder="مثال: 864500021354897" 
                  value={imei}
                  onChange={(e) => setImei(e.target.value.replace(/\D/g, ""))}
                  className="form-input"
                  style={{ textAlign: "center", direction: "ltr" }}
                />
              </div>
              {searchError && (
                <div className="renew-error-banner">
                  <AlertCircle size={16} />
                  <span>{searchError}</span>
                </div>
              )}
              <button type="submit" className="btn-primary" style={{ marginTop: "15px" }}>
                <Search size={18} style={{ marginLeft: "8px" }} />
                <span>استعلام دستگاه</span>
              </button>
            </form>
          </div>
        )}

        {checkoutStep === "plan" && deviceInfo && (
          <div className="renew-step-plan">
            <h3 style={{ marginBottom: "20px" }}>مشخصات دستگاه یافت شده</h3>
            <div className="device-spec-card">
              <div className="spec-row">
                <span>مدل دستگاه:</span>
                <strong>{deviceInfo.model}</strong>
              </div>
              <div className="spec-row">
                <span>کد IMEI:</span>
                <strong style={{ direction: "ltr" }}>{deviceInfo.imei}</strong>
              </div>
              <div className="spec-row">
                <span>نام مالک:</span>
                <strong>{deviceInfo.ownerName}</strong>
              </div>
              <div className="spec-row">
                <span>تاریخ انقضا:</span>
                <strong style={{ color: "var(--danger)" }}>{deviceInfo.expiryDate} ({deviceInfo.status})</strong>
              </div>
            </div>

            <h3 style={{ margin: "25px 0 15px" }}>انتخاب طرح تمدید</h3>
            <div className="plans-grid">
              <div 
                onClick={() => setSelectedPlan(1)} 
                className={`plan-select-card ${selectedPlan === 1 ? "active" : ""}`}
              >
                <h4>طرح ۱ ساله</h4>
                <p className="plan-price">۱۵۰,۰۰۰ تومان</p>
                <span>شامل تمدید سرور و خدمات سیم‌کارت</span>
              </div>
              <div 
                onClick={() => setSelectedPlan(2)} 
                className={`plan-select-card ${selectedPlan === 2 ? "active" : ""}`}
              >
                <h4>طرح ۲ ساله</h4>
                <p className="plan-price">۲۷۰,۰۰۰ تومان</p>
                <span>شامل ۱۰٪ تخفیف تمدید طولانی‌مدت</span>
              </div>
            </div>

            <div className="plan-actions">
              <button onClick={() => setCheckoutStep("search")} className="btn-secondary">جستجوی مجدد</button>
              <button onClick={handlePayment} className="btn-primary">انتقال به درگاه پرداخت</button>
            </div>
          </div>
        )}

        {checkoutStep === "payment" && (
          <div className="renew-step-payment" style={{ textAlign: "center", padding: "40px 0" }}>
            <div className="loading-spinner"></div>
            <h3 style={{ marginTop: "20px", color: "var(--text-primary)" }}>درحال اتصال به درگاه شتاب...</h3>
            <p style={{ color: "var(--text-secondary)", fontSize: "14px", marginTop: "10px" }}>
              لطفا از دکمه‌های بازگشت مرورگر استفاده نکنید.
            </p>
          </div>
        )}

        {checkoutStep === "success" && (
          <div className="renew-step-success" style={{ textAlign: "center", padding: "30px 10px" }}>
            <div className="success-icon-wrapper">
              <ShieldCheck size={48} className="success-icon-check" />
            </div>
            <h2>پرداخت با موفقیت انجام شد</h2>
            <p style={{ color: "var(--text-secondary)", margin: "15px 0 25px", lineHeight: "1.8" }}>
              اشتراک دستگاه شما با کد IMEI <span style={{ direction: "ltr", display: "inline-block", fontWeight: "600" }}>{imei}</span> به مدت {selectedPlan} سال با موفقیت تمدید شد و ردیاب شما فعال گردید.
            </p>
            <div className="plan-actions" style={{ justifyContent: "center" }}>
              <button onClick={() => setCheckoutStep("search")} className="btn-primary">بستن و بازگشت</button>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}
