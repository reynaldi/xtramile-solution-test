type Country = { isoCode: string; name: string };
type City = { id: number; name: string; countryIsoCode: string}
type Weather = {
  city: string;
  country: string;
  timeUtc: string;
  tempF: number;
  tempC: number;
  dewPoint: number;
  humidity: number;
  pressure: number;
  visibility: number;
  windSpeed: number;
  windDirection: number;
  conditions: string;
};

const API_BASE = import.meta.env.VITE_API_BASE || 'https://localhost:7145/api';

export async function getCountries(): Promise<Country[]> {
  const res = await fetch(`${API_BASE}/countries`);
  return res.json();
}

export async function getCities(code: string): Promise<City[]> {
  const res = await fetch(`${API_BASE}/countries/${code}/cities`);
  if (!res.ok) throw new Error('Cities not found');
  return res.json();
}

export async function getWeather(city: string): Promise<Weather> {
  const res = await fetch(`${API_BASE}/weather/${encodeURIComponent(city)}`);
  if (!res.ok) throw new Error('Weather fetch error');
  return res.json();
}