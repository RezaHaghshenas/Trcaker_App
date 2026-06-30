import { MapPin, Phone, UserCheck, Search } from "lucide-react";
import { useState } from "react";

export default function Agents() {
  const [selectedProvince, setSelectedProvince] = useState<string>("all");
  const [searchQuery, setSearchQuery] = useState<string>("");

  const provinces = [
    { code: "all", name: "همه استان‌ها" },
    { code: "tehran", name: "تهران" },
    { code: "isfahan", name: "اصفهان" },
    { code: "khorasan", name: "خراسان رضوی" },
    { code: "fars", name: "فارس" },
    { code: "e-azarbaijan", name: "آذربایجان شرقی" }
  ];

  // Dummy installers list
  const installersList = [
    {
      id: 1,
      name: "فروشگاه و نصب تهران ردیاب",
      province: "tehran",
      city: "تهران",
      installer: "مهندس علوی",
      phone: "۰۲۱-۸۸۸۸۴۴۴۴",
      address: "تهران، خیابان ستارخان، نرسیده به پل یادگار، پلاک ۴۲۰"
    },
    {
      id: 2,
      name: "مرکز خدمات امنیتی سایا",
      province: "tehran",
      city: "تهران",
      installer: "آقای رضایی",
      phone: "۰۲۱-۷۷۷۷۱۱۱۱",
      address: "تهران، خیابان رسالت، بعد از مترو سرسبز، پلاک ۱۲"
    },
    {
      id: 3,
      name: "اسپرت و ردیابی نقش جهان",
      province: "isfahan",
      city: "اصفهان",
      installer: "مهندس صفوی",
      phone: "۰۳۱-۳۲۲۲۵۵۵۵",
      address: "اصفهان، بزرگراه جی، خیابان همدانیان، نبش کوچه ۸"
    },
    {
      id: 4,
      name: "رایان سیستم مشهد",
      province: "khorasan",
      city: "مشهد",
      installer: "آقای تقوی",
      phone: "۰۵۱-۳۷۷۷۸۸۸۸",
      address: "مشهد، بلوار قرنی، مجتمع تجاری مجد، طبقه اول، واحد ۱۲"
    },
    {
      id: 5,
      name: "لوکس خودرو پارس شیراز",
      province: "fars",
      city: "شیراز",
      installer: "آقای موسوی",
      phone: "۰۷۱-۳۲۳۳۹۹۹۹",
      address: "شیراز، خیابان ملاصدرا، کوچه ۴، پلاک ۱۰۰"
    },
    {
      id: 6,
      name: "مرکز تخصصی ردیاب سهند",
      province: "e-azarbaijan",
      city: "تبریز",
      installer: "مهندس تبریزی",
      phone: "۰۴۱-۳۳۳۳۲۲۲۲",
      address: "تبریز، بلوار ۲۹ بهمن، روبروی دانشگاه تبریز، مجتمع جام جم"
    }
  ];

  const filteredInstallers = installersList.filter((item) => {
    const matchesProvince = selectedProvince === "all" || item.province === selectedProvince;
    const matchesSearch = 
      item.name.toLowerCase().includes(searchQuery.toLowerCase()) ||
      item.installer.toLowerCase().includes(searchQuery.toLowerCase()) ||
      item.city.toLowerCase().includes(searchQuery.toLowerCase());
    return matchesProvince && matchesSearch;
  });

  return (
    <div className="landing-agents-page">
      <div className="section-title">
        <h2>نمایندگی‌های نصب و فروش ترکینو</h2>
        <p>برای نصب ردیاب روی وسیله نقلیه خود به نزدیک‌ترین نمایندگی مجاز در شهر خود مراجعه فرمایید</p>
      </div>

      {/* Filter and Search Bar */}
      <div className="agents-filter-bar glass">
        <div className="filter-group-item">
          <select 
            value={selectedProvince} 
            onChange={(e) => setSelectedProvince(e.target.value)}
            className="filter-select-input"
          >
            {provinces.map((prov) => (
              <option key={prov.code} value={prov.code}>
                {prov.name}
              </option>
            ))}
          </select>
        </div>

        <div className="search-group-item">
          <div className="search-input-wrapper">
            <Search size={18} className="search-bar-icon" />
            <input 
              type="text" 
              placeholder="جستجوی نام فروشگاه، نصاب یا شهر..." 
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              className="agents-search-input"
            />
          </div>
        </div>
      </div>

      {/* Agents List Grid */}
      <div className="agents-list-grid">
        {filteredInstallers.length > 0 ? (
          filteredInstallers.map((agent) => (
            <div key={agent.id} className="agent-card glass">
              <div className="agent-card-header">
                <h3>{agent.name}</h3>
                <span className="city-tag">{agent.city}</span>
              </div>
              <div className="agent-card-body">
                <div className="agent-info-line">
                  <UserCheck size={16} />
                  <span>کارشناس نصب: {agent.installer}</span>
                </div>
                <div className="agent-info-line">
                  <Phone size={16} />
                  <span style={{ direction: "ltr" }}>{agent.phone}</span>
                </div>
                <div className="agent-info-line">
                  <MapPin size={16} />
                  <span>{agent.address}</span>
                </div>
              </div>
            </div>
          ))
        ) : (
          <div className="agents-not-found glass">
            <p>متأسفانه هیچ نماینده‌ای با مشخصات وارد شده یافت نشد.</p>
          </div>
        )}
      </div>
    </div>
  );
}
