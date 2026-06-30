import { useEffect, useRef, useState } from "react";
import maplibregl from "maplibre-gl";
import "maplibre-gl/dist/maplibre-gl.css";
import * as signalR from "@microsoft/signalr";
import { Navigation, Eye, AlertCircle, Signal, Compass } from "lucide-react";

interface Device {
  deviceId: string;
  deviceIdentifier: string;
  status: "Online" | "Offline" | "PendingActivation";
  lastSeenAt?: string;
  vehicleModel?: string;
  vehiclePlateNumber?: string;
  lastLocation?: {
    latitude: number;
    longitude: number;
    speedKph?: number;
    heading?: number;
    altitudeMeters?: number;
    satellites?: number;
  };
}

interface DashboardProps {
  apiBaseUrl: string;
  token: string;
  theme: "dark" | "light";
  onSelectHistory: (device: Device) => void;
  onSubscriptionExpired?: () => void;
  onUnauthorized?: () => void;
}

export default function Dashboard({ apiBaseUrl, token, theme, onSelectHistory, onSubscriptionExpired, onUnauthorized }: DashboardProps) {
  const mapContainerRef = useRef<HTMLDivElement>(null);
  const mapRef = useRef<maplibregl.Map | null>(null);
  const markersRef = useRef<{ [key: string]: maplibregl.Marker }>({});
  const [devices, setDevices] = useState<Device[]>([]);
  const [selectedDevice, setSelectedDevice] = useState<Device | null>(null);
  const [connectionStatus, setConnectionStatus] = useState<"Connected" | "Connecting" | "Disconnected">("Connecting");
  const [mapTilerKey] = useState(localStorage.getItem("MAPTILER_API_KEY") || "");
  const lastSelectedIdRef = useRef<string | null>(null);

  // Automatically select the first device when loaded
  useEffect(() => {
    if (devices.length > 0 && !selectedDevice) {
      setSelectedDevice(devices[0]);
    }
  }, [devices, selectedDevice]);

  // Fly to selected device on load / selection change
  useEffect(() => {
    if (selectedDevice && selectedDevice.lastLocation && mapRef.current) {
      if (lastSelectedIdRef.current !== selectedDevice.deviceId) {
        lastSelectedIdRef.current = selectedDevice.deviceId;
        mapRef.current.flyTo({
          center: [selectedDevice.lastLocation.longitude, selectedDevice.lastLocation.latitude],
          zoom: 15,
          essential: true
        });
      }
    }
  }, [selectedDevice]);

  // Load devices
  useEffect(() => {
    const fetchDevices = async () => {
      try {
        const response = await fetch(`${apiBaseUrl}/api/tracking/my-devices?sessionToken=${token}`);
        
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
          // Map backend schema to UI schema
          const mapped: Device[] = data.map((d: any) => ({
            deviceId: d.deviceId,
            deviceIdentifier: d.deviceIdentifier,
            status: d.isOnline ? "Online" : "Offline",
            lastSeenAt: d.lastSeenAt,
            vehicleModel: d.vehicleModel,
            vehiclePlateNumber: d.vehiclePlateNumber,
            lastLocation: d.lastLocation ? {
              latitude: d.lastLocation.latitude,
              longitude: d.lastLocation.longitude,
              speedKph: d.lastLocation.speedKph,
              heading: d.lastLocation.heading,
              altitudeMeters: d.lastLocation.altitudeMeters,
              satellites: d.lastLocation.satellites
            } : undefined
          }));
          setDevices(mapped);
        }
      } catch (err) {
        console.error("Failed to load devices", err);
      }
    };

    fetchDevices();
  }, [apiBaseUrl, token]);

  const getMapStyle = () => {
    if (mapTilerKey) {
      return `https://api.maptiler.com/maps/streets-v2/style.json?key=${mapTilerKey}`;
    }
    
    return {
      version: 8 as const,
      sources: {
        "osm": {
          type: "raster" as const,
          tiles: [
            "https://a.tile.openstreetmap.org/{z}/{x}/{y}.png",
            "https://b.tile.openstreetmap.org/{z}/{x}/{y}.png",
            "https://c.tile.openstreetmap.org/{z}/{x}/{y}.png"
          ],
          tileSize: 256,
          attribution: "&copy; OpenStreetMap Contributors"
        }
      },
      layers: [
        {
          id: "osm",
          type: "raster" as const,
          source: "osm"
        }
      ]
    };
  };

  // Setup MapLibre
  useEffect(() => {
    if (!mapContainerRef.current) return;

    const map = new maplibregl.Map({
      container: mapContainerRef.current,
      style: getMapStyle() as any,
      center: [51.3890, 35.6892], // Tehran default coordinates
      zoom: 12
    });

    map.addControl(new maplibregl.NavigationControl(), "top-left");
    mapRef.current = map;

    return () => {
      map.remove();
    };
  }, [mapTilerKey]);

  // Watch and update map style on theme change
  useEffect(() => {
    const map = mapRef.current;
    if (map) {
      map.setStyle(getMapStyle() as any);
    }
  }, [theme]);

  // Update Markers on Map
  useEffect(() => {
    const map = mapRef.current;
    if (!map) return;

    devices.forEach((device) => {
      const loc = device.lastLocation;
      if (!loc) return;

      const markerId = device.deviceIdentifier;

      if (markersRef.current[markerId]) {
        // Update position
        markersRef.current[markerId].setLngLat([loc.longitude, loc.latitude]);
      } else {
        // Create custom element
        const el = document.createElement("div");
        el.className = "vehicle-marker";
        el.innerHTML = `
          <div style="transform: rotate(${loc.heading || 0}deg); display: flex; align-items: center; justify-content: center;">
            <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round">
              <path d="M12 2L2 22l10-6 10 6L12 2z"/>
            </svg>
          </div>
        `;

        el.addEventListener("click", () => {
          setSelectedDevice(device);
          map.flyTo({ center: [loc.longitude, loc.latitude], zoom: 15 });
        });

        // Add to map
        const marker = new maplibregl.Marker({ element: el })
          .setLngLat([loc.longitude, loc.latitude])
          .addTo(map);

        markersRef.current[markerId] = marker;
      }
    });
  }, [devices]);

  // Setup SignalR connection
  useEffect(() => {
    const hubUrl = `${apiBaseUrl}/hubs/tracking?token=${token}`;
    const newConnection = new signalR.HubConnectionBuilder()
      .withUrl(hubUrl)
      .withAutomaticReconnect()
      .build();

    newConnection.start()
      .then(() => {
        setConnectionStatus("Connected");
        console.log("SignalR Connected to tracking hub.");
      })
      .catch((err) => {
        setConnectionStatus("Disconnected");
        console.error("SignalR Connection failed", err);
      });

    newConnection.on("ReceiveLocationUpdate", (deviceIdentifier: string, locationPoint: any) => {
      console.log("Real-time update received for:", deviceIdentifier, locationPoint);

      setDevices((prevDevices) =>
        prevDevices.map((d) => {
          if (d.deviceIdentifier === deviceIdentifier) {
            return {
              ...d,
              status: "Online",
              lastSeenAt: new Date().toISOString(),
              lastLocation: {
                latitude: locationPoint.latitude,
                longitude: locationPoint.longitude,
                speedKph: locationPoint.speedKph,
                heading: locationPoint.heading,
                altitudeMeters: locationPoint.altitudeMeters,
                satellites: locationPoint.satellites
              }
            };
          }
          return d;
        })
      );
    });

    return () => {
      newConnection.stop();
    };
  }, [apiBaseUrl, token]);

  const selectDeviceOnMap = (device: Device) => {
    setSelectedDevice(device);
    const loc = device.lastLocation;
    if (loc && mapRef.current) {
      mapRef.current.flyTo({
        center: [loc.longitude, loc.latitude],
        zoom: 15,
        essential: true
      });
    }
  };

  return (
    <div className="app-layout">
      {/* Sidebar Panel */}
      <div className="sidebar glass">
        <div className="sidebar-header">
          <div className="sidebar-brand">
            <h1>کنترل پنل ردیابی</h1>
            <p>مشاهده وضعیت آنی خودروها</p>
          </div>
          <div 
            className={`status-badge ${connectionStatus === "Connected" ? "online" : "offline"}`}
            title={`وضعیت ارتباط با سرور: ${connectionStatus}`}
          >
            <span className="status-dot"></span>
            {connectionStatus === "Connected" ? "متصل" : "ارتباط قطع"}
          </div>
        </div>

        <div className="sidebar-content">
          {devices.length === 0 ? (
            <div style={{ textAlign: "center", color: "var(--text-secondary)", marginTop: "40px" }}>
              <AlertCircle size={32} style={{ marginBottom: "10px", opacity: 0.5 }} />
              <p>هیچ ردیابی یافت نشد.</p>
            </div>
          ) : (
            devices.map((device) => (
              <div
                key={device.deviceId}
                className={`device-item ${selectedDevice?.deviceId === device.deviceId ? "active" : ""}`}
                onClick={() => selectDeviceOnMap(device)}
              >
                <div className="device-item-header">
                  <span className="device-title">
                    <Navigation size={16} style={{ color: "var(--accent-color)" }} />
                    {device.vehicleModel || device.deviceIdentifier}
                  </span>
                  <span className={`status-badge ${device.status === "Online" ? "online" : "offline"}`}>
                    <span className="status-dot"></span>
                    {device.status === "Online" ? "آنلاین" : "آفلاین"}
                  </span>
                </div>

                <div className="device-info-row">
                  <span className="device-info-item">
                    <Compass size={13} style={{ marginLeft: "4px" }} />
                    {device.lastLocation?.speedKph ? `${Math.round(device.lastLocation.speedKph)} کیلومتر/ساعت` : "سکون"}
                  </span>
                  <span className="device-info-item">
                    {device.vehiclePlateNumber || "بدون پلاک"}
                  </span>
                </div>

                {device.lastLocation && (
                  <div style={{ display: "flex", gap: "10px", marginTop: "5px" }}>
                    <button
                      className="nav-tab-btn"
                      style={{ padding: "6px 10px", fontSize: "11px", background: "rgba(255,255,255,0.03)" }}
                      onClick={(e) => {
                        e.stopPropagation();
                        onSelectHistory(device);
                      }}
                    >
                      <Eye size={12} />
                      تاریخچه سفر
                    </button>
                  </div>
                )}
              </div>
            ))
          )}
        </div>

        {selectedDevice && selectedDevice.lastLocation && (
          <div style={{ padding: "20px", borderTop: "1px solid var(--glass-border)", background: "rgba(255,255,255,0.01)" }}>
            <h3 style={{ fontSize: "15px", marginBottom: "12px", color: "#fff", textAlign: "right" }}>جزییات موقعیت</h3>
            <div style={{ display: "flex", flexDirection: "column", gap: "8px", fontSize: "13px" }}>
              <div style={{ display: "flex", justifyContent: "space-between" }}>
                <span style={{ color: "var(--text-secondary)" }}>طول و عرض جغرافیایی:</span>
                <span style={{ direction: "ltr" }}>{selectedDevice.lastLocation.latitude.toFixed(5)}, {selectedDevice.lastLocation.longitude.toFixed(5)}</span>
              </div>
              <div style={{ display: "flex", justifyContent: "space-between" }}>
                <span style={{ color: "var(--text-secondary)" }}>سرعت:</span>
                <span>{selectedDevice.lastLocation.speedKph ? `${Math.round(selectedDevice.lastLocation.speedKph)} کیلومتر/ساعت` : "۰"}</span>
              </div>
              <div style={{ display: "flex", justifyContent: "space-between" }}>
                <span style={{ color: "var(--text-secondary)" }}>تعداد ماهواره‌ها:</span>
                <span style={{ display: "flex", alignItems: "center", gap: "4px" }}>
                  <Signal size={12} style={{ color: "var(--success)" }} />
                  {selectedDevice.lastLocation.satellites || 0}
                </span>
              </div>
              <div style={{ display: "flex", justifyContent: "space-between" }}>
                <span style={{ color: "var(--text-secondary)" }}>ارتفاع از دریا:</span>
                <span>{selectedDevice.lastLocation.altitudeMeters ? `${Math.round(selectedDevice.lastLocation.altitudeMeters)} متر` : "نامشخص"}</span>
              </div>
            </div>
          </div>
        )}
      </div>

      {/* Full screen Map */}
      <div className="map-container" ref={mapContainerRef} />
    </div>
  );
}
