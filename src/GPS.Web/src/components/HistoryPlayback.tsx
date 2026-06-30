import { useEffect, useRef, useState } from "react";
import maplibregl from "maplibre-gl";
import "maplibre-gl/dist/maplibre-gl.css";
import { Play, Pause, Calendar, Search, ArrowRight } from "lucide-react";

interface Device {
  deviceId: string;
  deviceIdentifier: string;
  vehicleModel?: string;
}

interface LocationPoint {
  recordedAt: string;
  latitude: number;
  longitude: number;
  speedKph?: number;
  heading?: number;
}

interface HistoryPlaybackProps {
  apiBaseUrl: string;
  token: string;
  device: Device;
  theme: "dark" | "light";
  onBack: () => void;
  onSubscriptionExpired?: () => void;
  onUnauthorized?: () => void;
}

export default function HistoryPlayback({ apiBaseUrl, token, device, theme, onBack, onSubscriptionExpired, onUnauthorized }: HistoryPlaybackProps) {
  const mapContainerRef = useRef<HTMLDivElement>(null);
  const mapRef = useRef<maplibregl.Map | null>(null);
  const playMarkerRef = useRef<maplibregl.Marker | null>(null);
  const [locations, setLocations] = useState<LocationPoint[]>([]);
  const [loading, setLoading] = useState(false);
  const [isPlaying, setIsPlaying] = useState(false);
  const [currentIndex, setCurrentIndex] = useState(0);
  const [playbackSpeed, setPlaybackSpeed] = useState(1); // 1x, 2x, 5x, 10x
  
  // Date states (default to last 24 hours in local timezone)
  const [fromDate, setFromDate] = useState(() => {
    const d = new Date();
    d.setHours(d.getHours() - 24);
    const tzOffset = d.getTimezoneOffset() * 60000;
    return new Date(d.getTime() - tzOffset).toISOString().slice(0, 16);
  });
  const [toDate, setToDate] = useState(() => {
    const d = new Date();
    const tzOffset = d.getTimezoneOffset() * 60000;
    return new Date(d.getTime() - tzOffset).toISOString().slice(0, 16);
  });

  const [mapTilerKey] = useState(localStorage.getItem("MAPTILER_API_KEY") || "");
  const timerRef = useRef<any>(null);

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
      center: [51.3890, 35.6892],
      zoom: 12
    });

    map.addControl(new maplibregl.NavigationControl(), "top-left");
    mapRef.current = map;

    return () => {
      map.remove();
      if (timerRef.current) clearInterval(timerRef.current);
    };
  }, [mapTilerKey]);

  // Watch and update map style on theme change
  useEffect(() => {
    const map = mapRef.current;
    if (map) {
      map.setStyle(getMapStyle() as any);
    }
  }, [theme]);

  // Load history from API
  const handleLoadHistory = async () => {
    setLoading(true);
    setIsPlaying(false);
    setCurrentIndex(0);
    if (timerRef.current) clearInterval(timerRef.current);
    
    try {
      const fromIso = new Date(fromDate).toISOString();
      const toIso = new Date(toDate).toISOString();

      const response = await fetch(
        `${apiBaseUrl}/api/tracking/devices/${device.deviceIdentifier}/locations?from=${fromIso}&to=${toIso}&sessionToken=${token}`
      );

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
        const sorted = data.map((d: any) => ({
          recordedAt: d.recordedAt,
          latitude: d.latitude,
          longitude: d.longitude,
          speedKph: d.speedKph,
          heading: d.heading
        })).reverse(); // API might return descending, reverse to ascending for playback

        setLocations(sorted);
        drawRouteOnMap(sorted);
      } else {
        setLocations([]);
        alert("هیچ داده‌ای برای این محدوده زمانی یافت نشد.");
      }
    } catch (err) {
      console.error(err);
      alert("خطا در بارگذاری تاریخچه سفر");
    } finally {
      setLoading(false);
    }
  };

  // Automatically load history on mount
  useEffect(() => {
    handleLoadHistory();
  }, []);

  const drawRouteOnMap = (routePoints: LocationPoint[]) => {
    const map = mapRef.current;
    if (!map || routePoints.length === 0) return;

    // Clear existing layer/source if exists
    if (map.getLayer("route")) map.removeLayer("route");
    if (map.getSource("route")) map.removeSource("route");

    // Remove existing playback marker
    if (playMarkerRef.current) {
      playMarkerRef.current.remove();
      playMarkerRef.current = null;
    }

    const coordinates = routePoints.map(p => [p.longitude, p.latitude]);

    // Fit map bounds to coordinates
    const bounds = new maplibregl.LngLatBounds();
    coordinates.forEach(coord => bounds.extend(coord as [number, number]));
    map.fitBounds(bounds, { padding: 50 });

    // Add path source
    map.addSource("route", {
      type: "geojson",
      data: {
        type: "Feature",
        properties: {},
        geometry: {
          type: "LineString",
          coordinates: coordinates
        }
      }
    });

    // Add path layer
    map.addLayer({
      id: "route",
      type: "line",
      source: "route",
      layout: {
        "line-join": "round",
        "line-cap": "round"
      },
      paint: {
        "line-color": "#6366f1",
        "line-width": 5,
        "line-opacity": 0.8
      }
    });

    // Create playback marker at start position
    const startPt = routePoints[0];
    const el = document.createElement("div");
    el.className = "vehicle-marker";
    el.innerHTML = `
      <div id="playback-pointer" style="transform: rotate(${startPt.heading || 0}deg); display: flex; align-items: center; justify-content: center;">
        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round">
          <path d="M12 2L2 22l10-6 10 6L12 2z"/>
        </svg>
      </div>
    `;

    const marker = new maplibregl.Marker({ element: el })
      .setLngLat([startPt.longitude, startPt.latitude])
      .addTo(map);

    playMarkerRef.current = marker;
  };

  // Handle Playback Interval
  useEffect(() => {
    if (isPlaying) {
      const intervalMs = Math.max(100, 1000 / playbackSpeed);

      timerRef.current = setInterval(() => {
        setCurrentIndex((prevIndex) => {
          if (prevIndex >= locations.length - 1) {
            setIsPlaying(false);
            clearInterval(timerRef.current);
            return prevIndex;
          }
          const nextIndex = prevIndex + 1;
          updateMarkerPosition(nextIndex);
          return nextIndex;
        });
      }, intervalMs);
    } else {
      if (timerRef.current) clearInterval(timerRef.current);
    }

    return () => {
      if (timerRef.current) clearInterval(timerRef.current);
    };
  }, [isPlaying, locations, playbackSpeed]);

  const updateMarkerPosition = (index: number) => {
    const marker = playMarkerRef.current;
    const map = mapRef.current;
    if (!marker || !map || locations.length <= index) return;

    const pt = locations[index];
    marker.setLngLat([pt.longitude, pt.latitude]);
    
    // Rotate pointer
    const pointer = document.getElementById("playback-pointer");
    if (pointer) {
      pointer.style.transform = `rotate(${pt.heading || 0}deg)`;
    }

    // Keep map centered during playback
    map.easeTo({ center: [pt.longitude, pt.latitude] });
  };

  const handleSliderChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const val = parseInt(e.target.value, 10);
    setCurrentIndex(val);
    updateMarkerPosition(val);
  };

  return (
    <div className="app-layout">
      {/* Sidebar Filter Panel */}
      <div className="sidebar glass">
        <div className="sidebar-header" style={{ justifyContent: "flex-start", gap: "10px" }}>
          <button 
            onClick={onBack} 
            style={{ background: "none", border: "none", color: "#fff", cursor: "pointer", display: "flex", alignItems: "center" }}
          >
            <ArrowRight size={20} />
          </button>
          <div className="sidebar-brand">
            <h1>تاریخچه سفر</h1>
            <p>{device.vehicleModel || device.deviceIdentifier}</p>
          </div>
        </div>

        <div className="sidebar-content">
          <div className="history-filter-card">
            <h3 style={{ fontSize: "14px", fontWeight: "600", color: "#fff", display: "flex", alignItems: "center", gap: "6px" }}>
              <Calendar size={15} style={{ color: "var(--accent-color)" }} />
              انتخاب بازه زمانی
            </h3>

            <div className="form-group" style={{ marginBottom: "10px" }}>
              <label>از تاریخ و ساعت</label>
              <input 
                type="datetime-local" 
                className="date-input" 
                value={fromDate}
                onChange={e => setFromDate(e.target.value)}
              />
            </div>

            <div className="form-group" style={{ marginBottom: "10px" }}>
              <label>تا تاریخ و ساعت</label>
              <input 
                type="datetime-local" 
                className="date-input" 
                value={toDate}
                onChange={e => setToDate(e.target.value)}
              />
            </div>

            <button 
              className="btn-primary" 
              onClick={handleLoadHistory}
              disabled={loading}
              style={{ display: "flex", alignItems: "center", justifyContent: "center", gap: "8px", marginTop: "5px" }}
            >
              <Search size={15} />
              {loading ? "در حال دریافت اطلاعات..." : "جستجوی مسیر"}
            </button>
          </div>

          {locations.length > 0 && (
            <div style={{ padding: "10px 0" }}>
              <h3 style={{ fontSize: "14px", color: "#fff", marginBottom: "12px" }}>خلاصه مسیر</h3>
              <div style={{ display: "flex", flexDirection: "column", gap: "8px", fontSize: "13px" }}>
                <div style={{ display: "flex", justifyContent: "space-between" }}>
                  <span style={{ color: "var(--text-secondary)" }}>تعداد کل نقاط ثبت شده:</span>
                  <span>{locations.length} نقطه</span>
                </div>
                <div style={{ display: "flex", justifyContent: "space-between" }}>
                  <span style={{ color: "var(--text-secondary)" }}>سرعت لحظه‌ای:</span>
                  <span>{locations[currentIndex]?.speedKph ? `${Math.round(locations[currentIndex].speedKph!)} کیلومتر/ساعت` : "سکون"}</span>
                </div>
                <div style={{ display: "flex", justifyContent: "space-between" }}>
                  <span style={{ color: "var(--text-secondary)" }}>زمان ثبت نقطه:</span>
                  <span style={{ direction: "ltr", fontSize: "12px" }}>{new Date(locations[currentIndex]?.recordedAt).toLocaleString("fa-IR")}</span>
                </div>
              </div>
            </div>
          )}
        </div>
      </div>

      {/* Playback Controls Overlay on Map */}
      {locations.length > 0 && (
        <div className="playback-controls glass">
          <button 
            className="playback-btn" 
            onClick={() => setIsPlaying(!isPlaying)}
          >
            {isPlaying ? <Pause size={20} /> : <Play size={20} />}
          </button>

          <div className="playback-timeline">
            <div className="timeline-slider-wrapper">
              <input 
                type="range" 
                className="timeline-slider"
                min={0}
                max={locations.length - 1}
                value={currentIndex}
                onChange={handleSliderChange}
              />
            </div>
            <div className="timeline-labels">
              <span>شروع</span>
              <span style={{ direction: "ltr" }}>
                {currentIndex + 1} / {locations.length}
              </span>
              <span>پایان</span>
            </div>
          </div>

          <div style={{ display: "flex", alignItems: "center", gap: "8px" }}>
            <span style={{ fontSize: "11px", color: "var(--text-secondary)" }}>سرعت پخش:</span>
            <select 
              className="speed-select"
              value={playbackSpeed}
              onChange={(e) => setPlaybackSpeed(parseFloat(e.target.value))}
            >
              <option value="1">1x</option>
              <option value="2">2x</option>
              <option value="5">5x</option>
              <option value="10">10x</option>
            </select>
          </div>
        </div>
      )}

      {/* Map Container */}
      <div className="map-container" ref={mapContainerRef} />
    </div>
  );
}
