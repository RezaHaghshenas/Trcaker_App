import { Check, X } from "lucide-react";

interface ProductsProps {
  setRoute: (route: string) => void;
  setSelectedProduct: (product: any) => void;
}

export default function Products({ setRoute, setSelectedProduct }: ProductsProps) {
  const productList = [
    {
      id: "t100",
      name: "ردیاب خودرو ترکینو مدل T100",
      image: "/assets/trackino/ChatGPT Image Jun 25, 2026, 04_56_41 PM.png",
      price: "۱۲,۲۵۰,۰۰۰ تومان",
      type: "سیمی (اتصال به برق خودرو)",
      desc: "حرفه‌ای‌ترین و کامل‌ترین ردیاب خودرو ترکینو با پشتیبانی از سیستم هشدار صوتی، خاموش‌کن و باتری بک‌آپ داخلی پرقدرت.",
      specs: ["خاموش کردن از راه دور", "هشدار باز شدن درب‌ها", "دکمه اضطراری SOS", "امکان شنود داخل خودرو", "باتری بک‌آپ ۴۵۰ میلی‌آمپر"]
    },
    {
      id: "b60",
      name: "ردیاب موتور و خودرو مدل B60",
      image: "/assets/trackino/ChatGPT Image Jun 25, 2026, 05_00_38 PM.png",
      price: "۸,۲۰۰,۰۰۰ تومان",
      type: "سیمی (کم‌مصرف)",
      desc: "طراحی شده برای موتورسیکلت و خودروهای سبک با ابعاد بسیار کوچک و سیستم مصرف هوشمند باتری برای عدم خوابیدن باتری وسیله نقلیه.",
      specs: ["ابعاد بسیار کوچک و عایق ضد آب", "خاموش کردن از راه دور", "هشدار جابجایی جرثقیل", "مصرف باتری بسیار ناچیز", "باتری داخلی ۱۵۰ میلی‌آمپر"]
    },
    {
      id: "m8",
      name: "ردیاب آهنربایی ترکینو مدل M8",
      image: "/assets/trackino/ChatGPT Image Jun 25, 2026, 05_07_21 PM.png",
      price: "۱۴,۵۰۰,۰۰۰ تومان",
      type: "بی‌سیم (شارژی آهنربایی)",
      desc: "بدون نیاز به سیم‌کشی با سنسور آهنربای بسیار قدرتمند نظامی و باتری داخلی فوق‌العاده با شارژدهی تا ۳۰ روز مداوم.",
      specs: ["بدون نیاز به نصب و سیم‌کشی", "آهنربای نئودیمیوم بسیار قوی", "باتری داخلی ۱۰۰۰۰ میلی‌آمپر", "هشدار جدا شدن دستگاه", "ضد آب و گرد و غبار IP67"]
    }
  ];

  const handleProductClick = (prod: any) => {
    setSelectedProduct(prod);
    setRoute("landing-product-details");
  };

  return (
    <div className="landing-products-page">
      <div className="section-title">
        <h2>محصولات ردیاب ترکینو</h2>
        <p>بهترین ردیاب‌های جی‌پی‌اس برای انواع وسایل نقلیه سبک، سنگین و موتورسیکلت</p>
      </div>

      <div className="products-list-grid">
        {productList.map((prod) => (
          <div key={prod.id} className="product-card glass">
            <div className="product-card-image" style={{ backgroundImage: `url("${prod.image}")` }}></div>
            <div className="product-card-content">
              <span className="product-badge">{prod.type}</span>
              <h3>{prod.name}</h3>
              <p className="product-desc">{prod.desc}</p>
              <div className="product-card-price">{prod.price}</div>
              <div className="product-card-actions">
                <button onClick={() => handleProductClick(prod)} className="btn-secondary">مشخصات فنی</button>
                <button onClick={() => setRoute("landing-contact")} className="btn-primary">درخواست خرید</button>
              </div>
            </div>
          </div>
        ))}
      </div>

      {/* Comparison Table */}
      <section className="comparison-section">
        <div className="section-title">
          <h2>جدول مقایسه مدل‌ها</h2>
        </div>
        <div className="comparison-table-wrapper glass">
          <table className="comparison-table">
            <thead>
              <tr>
                <th>قابلیت‌ها / ویژگی‌ها</th>
                <th>ترکینو T100 (حرفه‌ای)</th>
                <th>ترکینو B60 (کم‌جا)</th>
                <th>ترکینو M8 (آهنربایی)</th>
              </tr>
            </thead>
            <tbody>
              <tr>
                <td className="feature-name">نوع اتصال</td>
                <td>سیم‌کشی ثابت</td>
                <td>سیم‌کشی ثابت</td>
                <td>بی‌سیم (شارژی)</td>
              </tr>
              <tr>
                <td className="feature-name">خاموش کردن از راه دور</td>
                <td><Check className="icon-check" /></td>
                <td><Check className="icon-check" /></td>
                <td><X className="icon-x" /></td>
              </tr>
              <tr>
                <td className="feature-name">سنسور ضربه و لرزش</td>
                <td><Check className="icon-check" /></td>
                <td><Check className="icon-check" /></td>
                <td><Check className="icon-check" /></td>
              </tr>
              <tr>
                <td className="feature-name">میکروفون داخلی (شنود)</td>
                <td><Check className="icon-check" /></td>
                <td><X className="icon-x" /></td>
                <td><Check className="icon-check" /></td>
              </tr>
              <tr>
                <td className="feature-name">مدت شارژدهی باتری داخلی</td>
                <td>تا ۱۲ ساعت (پس از قطع برق)</td>
                <td>تا ۴ ساعت (پس از قطع برق)</td>
                <td>تا ۳۰ روز (استفاده مداوم)</td>
              </tr>
              <tr>
                <td className="feature-name">نیاز به نصاب متخصص</td>
                <td>بله</td>
                <td>بله</td>
                <td>خیر (نصب فوری)</td>
              </tr>
            </tbody>
          </table>
        </div>
      </section>
    </div>
  );
}
