import { useState, useEffect } from "react";
import { LogOut, Plus, Trash2, CheckCircle2, MessageSquare, MapPin, Tablet, ShieldAlert, ArrowLeft } from "lucide-react";

interface AdminPanelProps {
  setRoute: (route: string) => void;
}

export default function AdminPanel({ setRoute }: AdminPanelProps) {
  const [isAdminLoggedIn, setIsAdminLoggedIn] = useState<boolean>(() => {
    return sessionStorage.getItem("admin_logged_in") === "true";
  });
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [loginError, setLoginError] = useState("");
  
  // Dashboard Tabs
  const [activeTab, setActiveTab] = useState<"devices" | "messages" | "agents">("devices");

  // State lists
  const [devices, setDevices] = useState<any[]>([]);
  const [messages, setMessages] = useState<any[]>([]);
  const [agents, setAgents] = useState<any[]>([]);

  // Add items state
  const [newImei, setNewImei] = useState("");
  const [newModel, setNewModel] = useState("Trackino T100");
  const [newOwner, setNewOwner] = useState("");
  
  // Populate local storage with default mock data if empty
  useEffect(() => {
    // 1. Devices Mock
    const localDevices = localStorage.getItem("admin_devices");
    if (!localDevices) {
      const defaultDevices = [
        { id: 1, imei: "864500021354897", model: "Trackino T100", owner: "رضا حق‌شناس", expiryDate: "۱۴۰۴/۱۲/۲۰", status: "منقضی شده" },
        { id: 2, imei: "864500054789123", model: "Trackino B60", owner: "علی محمدی", expiryDate: "۱۴۰۶/۰۵/۱۰", status: "فعال" },
        { id: 3, imei: "864500011223344", model: "Trackino M8", owner: "مریم حسینی", expiryDate: "۱۴۰۵/۰۹/۱۸", status: "فعال" }
      ];
      localStorage.setItem("admin_devices", JSON.stringify(defaultDevices));
      setDevices(defaultDevices);
    } else {
      setDevices(JSON.parse(localDevices));
    }

    // 2. Messages Mock
    const localMessages = localStorage.getItem("admin_messages");
    if (!localMessages) {
      const defaultMessages = [
        { id: 1, name: "حمید رضایی", mobile: "۰۹۱۲۳۴۵۶۷۸۹", subject: "درخواست نمایندگی اصفهان", message: "سلام، من مغازه لوکس خودرو دارم و علاقه‌مند به دریافت نمایندگی نصب و فروش ردیاب ترکینو در استان اصفهان هستم. لطفا تماس بگیرید.", date: "۱۴۰۵/۰۳/۲۴", read: false },
        { id: 2, name: "سارا کریمی", mobile: "۰۹۳۵۹۹۹۸۸۷۷", subject: "سوال در مورد ردیاب آهنربایی", message: "سلام خسته نباشید، ردیاب آهنربایی M8 چند ساعت نیاز به شارژ دارد و آیا باتری زاپاس هم دارد؟", date: "۱۴۰۵/۰۳/۲۲", read: true }
      ];
      localStorage.setItem("admin_messages", JSON.stringify(defaultMessages));
      setMessages(defaultMessages);
    } else {
      setMessages(JSON.parse(localMessages));
    }

    // 3. Agents Mock
    const localAgents = localStorage.getItem("admin_agents");
    if (!localAgents) {
      const defaultAgents = [
        { id: 1, name: "تهران ردیاب", city: "تهران", installer: "مهندس علوی", phone: "۰۲۱-۸۸۸۸۴۴۴۴" },
        { id: 2, name: "خدمات امنیتی سایا", city: "تهران", installer: "آقای رضایی", phone: "۰۲۱-۷۷۷۷۱۱۱۱" },
        { id: 3, name: "اسپرت نقش جهان", city: "اصفهان", installer: "مهندس صفوی", phone: "۰۳۱-۳۲۲۲۵۵۵۵" }
      ];
      localStorage.setItem("admin_agents", JSON.stringify(defaultAgents));
      setAgents(defaultAgents);
    } else {
      setAgents(JSON.parse(localAgents));
    }
  }, []);

  const handleAdminLogin = (e: React.FormEvent) => {
    e.preventDefault();
    if (username === "admin" && password === "admin") {
      sessionStorage.setItem("admin_logged_in", "true");
      setIsAdminLoggedIn(true);
      setLoginError("");
    } else {
      setLoginError("نام کاربری یا رمز عبور اشتباه است.");
    }
  };

  const handleAdminLogout = () => {
    sessionStorage.removeItem("admin_logged_in");
    setIsAdminLoggedIn(false);
    setUsername("");
    setPassword("");
  };

  // Device Actions
  const handleAddDevice = (e: React.FormEvent) => {
    e.preventDefault();
    if (!newImei || !newOwner) return;

    const newDevice = {
      id: Date.now(),
      imei: newImei,
      model: newModel,
      owner: newOwner,
      expiryDate: "۱۴۰۶/۰۴/۰۱",
      status: "فعال"
    };

    const updated = [newDevice, ...devices];
    setDevices(updated);
    localStorage.setItem("admin_devices", JSON.stringify(updated));
    setNewImei("");
    setNewOwner("");
  };

  const handleDeleteDevice = (id: number) => {
    const updated = devices.filter(d => d.id !== id);
    setDevices(updated);
    localStorage.setItem("admin_devices", JSON.stringify(updated));
  };

  // Message Actions
  const handleMarkAsRead = (id: number) => {
    const updated = messages.map(m => {
      if (m.id === id) return { ...m, read: true };
      return m;
    });
    setMessages(updated);
    localStorage.setItem("admin_messages", JSON.stringify(updated));
  };

  const handleDeleteMessage = (id: number) => {
    const updated = messages.filter(m => m.id !== id);
    setMessages(updated);
    localStorage.setItem("admin_messages", JSON.stringify(updated));
  };

  if (!isAdminLoggedIn) {
    return (
      <div className="login-container">
        <div className="login-card glass">
          <div className="login-header">
            <h2>پنل مدیریت ترکینو</h2>
            <p>جهت دسترسی به داشبورد ادمین مشخصات خود را وارد نمایید</p>
          </div>
          <form onSubmit={handleAdminLogin}>
            <div className="form-group">
              <label>نام کاربری</label>
              <input 
                type="text" 
                value={username}
                onChange={(e) => setUsername(e.target.value)}
                className="form-input" 
                style={{ direction: "ltr" }}
                required 
              />
            </div>
            <div className="form-group">
              <label>رمز عبور</label>
              <input 
                type="password" 
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                className="form-input" 
                style={{ direction: "ltr" }}
                required 
              />
            </div>
            {loginError && (
              <div className="renew-error-banner" style={{ marginBottom: "15px" }}>
                <ShieldAlert size={16} />
                <span>{loginError}</span>
              </div>
            )}
            <button type="submit" className="btn-primary">ورود به پنل ادمین</button>
          </form>
          <button 
            onClick={() => setRoute("landing-home")} 
            className="btn-secondary" 
            style={{ marginTop: "15px", display: "flex", justifyContent: "center", alignItems: "center", gap: "8px", width: "100%" }}
          >
            <ArrowLeft size={16} />
            <span>بازگشت به سایت</span>
          </button>
        </div>
      </div>
    );
  }

  // Dashboard Stats Calculations
  const stats = {
    devicesCount: devices.length,
    unreadMessages: messages.filter(m => !m.read).length,
    activeAgents: agents.length
  };

  return (
    <div className="admin-panel-dashboard">
      {/* Top Header */}
      <header className="admin-header glass">
        <div className="admin-header-container">
          <div className="admin-header-left">
            <button onClick={handleAdminLogout} className="logout-button">
              <LogOut size={16} style={{ marginLeft: "8px" }} />
              <span>خروج از پنل</span>
            </button>
            <button onClick={() => setRoute("landing-home")} className="btn-secondary" style={{ padding: "8px 16px", borderRadius: "8px" }}>
              مشاهده سایت عمومی
            </button>
          </div>
          <div className="admin-header-right">
            <h2>پنل ادمین ترکینو (Trackino Admin)</h2>
          </div>
        </div>
      </header>

      <div className="admin-dashboard-container">
        {/* Statistics Cards */}
        <section className="admin-stats-grid">
          <div className="admin-stat-card glass">
            <div className="stat-card-icon" style={{ background: "rgba(99,102,241,0.1)", color: "var(--accent-color)" }}>
              <Tablet size={24} />
            </div>
            <div className="stat-card-info">
              <h3>تعداد دستگاه‌ها</h3>
              <p>{stats.devicesCount} ردیاب ثبت شده</p>
            </div>
          </div>

          <div className="admin-stat-card glass">
            <div className="stat-card-icon" style={{ background: "rgba(16,185,129,0.1)", color: "var(--success)" }}>
              <MessageSquare size={24} />
            </div>
            <div className="stat-card-info">
              <h3>پیام‌های جدید</h3>
              <p>{stats.unreadMessages} پیام خوانده‌نشده</p>
            </div>
          </div>

          <div className="admin-stat-card glass">
            <div className="stat-card-icon" style={{ background: "rgba(245,158,11,0.1)", color: "var(--warning)" }}>
              <MapPin size={24} />
            </div>
            <div className="stat-card-info">
              <h3>نمایندگان فعال</h3>
              <p>{stats.activeAgents} نصاب فعال</p>
            </div>
          </div>
        </section>

        {/* Tabs Section */}
        <div className="admin-tabs-layout">
          <div className="admin-sidebar glass">
            <button 
              className={`admin-sidebar-btn ${activeTab === "devices" ? "active" : ""}`}
              onClick={() => setActiveTab("devices")}
            >
              مدیریت دستگاه‌ها (IMEI)
            </button>
            <button 
              className={`admin-sidebar-btn ${activeTab === "messages" ? "active" : ""}`}
              onClick={() => setActiveTab("messages")}
            >
              پیام‌های دریافتی
            </button>
            <button 
              className={`admin-sidebar-btn ${activeTab === "agents" ? "active" : ""}`}
              onClick={() => setActiveTab("agents")}
            >
              لیست نمایندگان
            </button>
          </div>

          <div className="admin-content-pane">
            {/* Devices Tab */}
            {activeTab === "devices" && (
              <div className="admin-pane-card glass">
                <h3>مدیریت ردیاب‌ها و کدهای سخت‌افزاری</h3>
                
                {/* Form to Add Device */}
                <form onSubmit={handleAddDevice} className="admin-add-form">
                  <div className="form-row-inputs">
                    <div className="form-group">
                      <label>کد IMEI (۱۵ رقم)</label>
                      <input 
                        type="text" 
                        maxLength={15} 
                        value={newImei}
                        onChange={(e) => setNewImei(e.target.value.replace(/\D/g, ""))}
                        placeholder="مثال: 864500000000000"
                        className="form-input" 
                        style={{ textAlign: "center", direction: "ltr" }}
                        required 
                      />
                    </div>
                    <div className="form-group">
                      <label>نام مالک ردیاب</label>
                      <input 
                        type="text" 
                        value={newOwner}
                        onChange={(e) => setNewOwner(e.target.value)}
                        placeholder="نام و فامیل مشتری"
                        className="form-input" 
                        required 
                      />
                    </div>
                    <div className="form-group">
                      <label>مدل ردیاب</label>
                      <select 
                        value={newModel} 
                        onChange={(e) => setNewModel(e.target.value)}
                        className="filter-select-input"
                        style={{ height: "48px" }}
                      >
                        <option value="Trackino T100">Trackino T100 (سیمی)</option>
                        <option value="Trackino B60">Trackino B60 (موتور)</option>
                        <option value="Trackino M8">Trackino M8 (آهنربایی)</option>
                      </select>
                    </div>
                  </div>
                  <button type="submit" className="btn-primary" style={{ display: "inline-flex", alignItems: "center", gap: "8px", width: "auto", alignSelf: "flex-end" }}>
                    <Plus size={16} />
                    <span>افزودن دستگاه</span>
                  </button>
                </form>

                {/* Devices Table */}
                <div className="admin-table-wrapper" style={{ marginTop: "24px" }}>
                  <table className="admin-table">
                    <thead>
                      <tr>
                        <th>کد IMEI</th>
                        <th>مدل</th>
                        <th>مالک</th>
                        <th>تاریخ انقضا</th>
                        <th>وضعیت</th>
                        <th>عملیات</th>
                      </tr>
                    </thead>
                    <tbody>
                      {devices.map((device) => (
                        <tr key={device.id}>
                          <td style={{ direction: "ltr", fontFamily: "monospace" }}>{device.imei}</td>
                          <td>{device.model}</td>
                          <td>{device.owner}</td>
                          <td>{device.expiryDate}</td>
                          <td>
                            <span className={`status-badge ${device.status === "فعال" ? "online" : "offline"}`}>
                              <span className="status-dot"></span>
                              <span>{device.status}</span>
                            </span>
                          </td>
                          <td>
                            <button onClick={() => handleDeleteDevice(device.id)} className="btn-delete" title="حذف دستگاه">
                              <Trash2 size={16} />
                            </button>
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              </div>
            )}

            {/* Messages Tab */}
            {activeTab === "messages" && (
              <div className="admin-pane-card glass">
                <h3>پیام‌های ارسالی فرم تماس با ما</h3>
                <div className="admin-messages-list" style={{ marginTop: "20px" }}>
                  {messages.length > 0 ? (
                    messages.map((msg) => (
                      <div key={msg.id} className={`admin-msg-item glass ${!msg.read ? "unread" : ""}`}>
                        <div className="msg-header">
                          <div className="msg-header-right">
                            <h4>{msg.name}</h4>
                            <span className="msg-phone" style={{ direction: "ltr" }}>{msg.mobile}</span>
                          </div>
                          <span className="msg-date">{msg.date}</span>
                        </div>
                        <div className="msg-subject">موضوع: {msg.subject}</div>
                        <p className="msg-body-content">{msg.message}</p>
                        <div className="msg-actions">
                          {!msg.read && (
                            <button onClick={() => handleMarkAsRead(msg.id)} className="btn-read" style={{ display: "inline-flex", alignItems: "center", gap: "6px" }}>
                              <CheckCircle2 size={14} />
                              <span>مارک به عنوان خوانده شده</span>
                            </button>
                          )}
                          <button onClick={() => handleDeleteMessage(msg.id)} className="btn-delete">
                            <Trash2 size={16} />
                          </button>
                        </div>
                      </div>
                    ))
                  ) : (
                    <p style={{ color: "var(--text-secondary)", textAlign: "center" }}>هیچ پیامی دریافت نشده است.</p>
                  )}
                </div>
              </div>
            )}

            {/* Agents Tab */}
            {activeTab === "agents" && (
              <div className="admin-pane-card glass">
                <h3>لیست نمایندگان مجاز نصب و فروش</h3>
                <div className="admin-table-wrapper" style={{ marginTop: "20px" }}>
                  <table className="admin-table">
                    <thead>
                      <tr>
                        <th>نام فروشگاه</th>
                        <th>شهر</th>
                        <th>کارشناس نصب</th>
                        <th>تلفن تماس</th>
                      </tr>
                    </thead>
                    <tbody>
                      {agents.map((agent) => (
                        <tr key={agent.id}>
                          <td>{agent.name}</td>
                          <td>{agent.city}</td>
                          <td>{agent.installer}</td>
                          <td style={{ direction: "ltr" }}>{agent.phone}</td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              </div>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}
