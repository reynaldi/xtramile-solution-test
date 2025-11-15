import { useEffect, useState } from 'react';
import { getCountries, getCities, getWeather } from './api';

export default function App() {
  const [countries, setCountries] = useState<{ isoCode: string; name: string }[]>([]);
  const [cities, setCities] = useState<{id: number; name: string; countryIsoCode: string}[]>([]);
  const [selectedCountry, setSelectedCountry] = useState('');
  const [selectedCity, setSelectedCity] = useState('');
  const [weather, setWeather] = useState<any>(null);

  useEffect(() => {
    getCountries().then(setCountries);
  }, []);

  useEffect(() => {
    if (!selectedCountry) return;
    getCities(selectedCountry).then((cities) => {
      setCities(cities);
    }).catch(() => {
      setCities([]);
    });
  }, [selectedCountry]);

  useEffect(() => {
    if (!selectedCity) return;
    getWeather(selectedCity).then((weather) => {
      setWeather(weather);
    }).catch(() => {
      setWeather(null);
    });
  }, [selectedCity]);

  return (
    <div style={{ padding: 20 }}>
      <h2>Country → City → Weather</h2>
      <div>
        <label>Country: </label>
        <select value={selectedCountry} onChange={(e) => setSelectedCountry(e.target.value)}>
          <option value="">-- choose --</option>
          {countries.map((c) => (
            <option key={c.isoCode} value={c.isoCode}>{c.name}</option>
          ))}
        </select>
      </div>

      <div style={{ marginTop: 8 }}>
        <label>City: </label>
        <select value={selectedCity} onChange={(e) => setSelectedCity(e.target.value)}>
          <option value="">-- choose --</option>
          {cities.map((city) => (
            <option key={city.countryIsoCode} value={city.name}>{city.name}</option>
          ))}
        </select>
      </div>

      <div style={{ marginTop: 12 }}>
        {weather ? (
          <div>
            <h3>{weather.city}, {weather.country}</h3>
            <div>UTC Time: {new Date(weather.timeUtc).toUTCString()}</div>
            <div>Temp: {weather.tempF} °F / {weather.tempC} °C</div>
            <div>Humidity: {weather.humidity}%</div>
            <div>Pressure: {weather.pressure} hPa</div>
            <div>Visibility: {weather.visibility} m</div>
            <div>Wind: {weather.windSpeed} m/s @ {weather.windDirection}°</div>
            <div>Conditions: {weather.conditions}</div>
          </div>
        ) : (
          <div>No weather selected</div>
        )}
      </div>
    </div>
  );
}