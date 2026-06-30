import { ArrowRight, CircleCheck } from "lucide-react";
import { useState } from "react";

interface DetailsProps {
  product: any;
  setRoute: (route: string) => void;
}

export default function ProductDetails({ product, setRoute }: DetailsProps) {
  const [activeTab, setActiveTab] = useState<"specs" | "install" | "manual">("specs");

  if (!product) {
    return (
      <div className="product-details-empty">
        <p>لطفاً ابتدا یک محصول را انتخاب کنید.</p>
        <button onClick={() => setRoute("landing-products")} className="btn-primary">
          <ArrowRight size={18} />
          <span>بازگشت به محصولات</span>
        </button>
      </div>
    );
  }

  return (
    <div className="landing-product-details-page">
      <div className="details-header">
        <button onClick={() => setRoute("landing-products")} className="back-link-btn">
          <ArrowRight size={18} />
          <span>بازگشت به لیست محصولات</span>
        </button>
      </div>

      <div className="product-details-container glass">
        <div className="product-details-gallery">
          <div className="main-details-image" style={{ backgroundImage: `url("${product.image}")` }}></div>
        </div>
        
        <div className="product-details-info">
          <h2>{product.name}</h2>
          <span className="details-type-tag">{product.type}</span>
          <p className="details-main-desc">{product.desc}</p>
          <div className="details-price-tag">قیمت دستگاه: {product.price}</div>
          
          <div className="details-checklist">
            {product.specs.map((spec: string, idx: number) => (
              <div key={idx} className="details-check-item">
                <CircleCheck size={18} className="check-color-icon" />
                <span>{spec}</span>
              </div>
            ))}
          </div>
          
          <button onClick={() => setRoute("landing-contact")} className="btn-primary" style={{ marginTop: "24px" }}>
            ثبت سفارش خرید و نصب
          </button>
        </div>
      </div>

      {/* Tabs Section */}
      <div className="details-tabs-container glass">
        <div className="details-tabs-headers">
          <button 
            className={`details-tab-header ${activeTab === "specs" ? "active" : ""}`}
            onClick={() => setActiveTab("specs")}
          >
            مشخصات فنی و فیزیکی
          </button>
          <button 
            className={`details-tab-header ${activeTab === "install" ? "active" : ""}`}
            onClick={() => setActiveTab("install")}
          >
            راهنمای نصب سیم‌کشی
          </button>
          <button 
            className={`details-tab-header ${activeTab === "manual" ? "active" : ""}`}
            onClick={() => setActiveTab("manual")}
          >
            دانلود کاتالوگ و راهنما
          </button>
        </div>

        <div className="details-tabs-content">
          {activeTab === "specs" && (
            <div className="tab-pane-content">
              <table className="specs-list-table">
                <tbody>
                  <tr>
                    <td>ولتاژ کاری</td>
                    <td>۹ الی ۹۰ ولت مستقیم (مناسب انواع خودرو و موتور)</td>
                  </tr>
                  <tr>
                    <td>دقت مکانیابی</td>
                    <td>کمتر از ۵ متر</td>
                  </tr>
                  <tr>
                    <td>شبکه‌های ارتباطی</td>
                    <td>GSM / GPRS / GNSS / LBS</td>
                  </tr>
                  <tr>
                    <td>حافظه داخلی</td>
                    <td>۶۴ مگابایت (ذخیره اطلاعات در نقاط فاقد پوشش سیمکارت)</td>
                  </tr>
                  <tr>
                    <td>دمای کاری</td>
                    <td>منهای ۲۰ الی مثبت ۷۰ درجه سانتی‌گراد</td>
                  </tr>
                </tbody>
              </table>
            </div>
          )}

          {activeTab === "install" && (
            <div className="tab-pane-content">
              <p style={{ lineHeight: "1.8", color: "var(--text-secondary)" }}>
                دستگاه‌های سیمی ردیاب ترکینو باید توسط کارشناس و نصاب مجاز نصب شوند تا گارانتی ۱۲ ماهه دستگاه معتبر باقی بماند.
                سیم‌کشی شامل اتصال سیم مثبت (قرمز)، سیم منفی (مشکی)، سیم کلید استارت ACC (نارنجی) و ماژول قطع سوخت/برق (رله قطع‌کن) می‌باشد.
                شما می‌توانید لیست نمایندگان مجاز نصب در شهر خود را در بخش «نمایندگی‌ها» بیابید.
              </p>
            </div>
          )}

          {activeTab === "manual" && (
            <div className="tab-pane-content" style={{ textAlign: "center", padding: "20px 0" }}>
              <p style={{ marginBottom: "15px", color: "var(--text-secondary)" }}>
                فایل راهنما و نرم‌افزار راه‌اندازی سریع این ردیاب را از لینک زیر دانلود نمایید:
              </p>
              <a href="#" className="btn-secondary" style={{ display: "inline-block", textDecoration: "none" }} onClick={(e) => e.preventDefault()}>
                دانلود کاتالوگ محصول (PDF)
              </a>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
