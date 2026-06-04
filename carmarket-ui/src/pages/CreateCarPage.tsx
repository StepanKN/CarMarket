import { useState } from 'react';
import { Navigate, useNavigate } from 'react-router-dom';
import { carsApi } from '../api/cars';
import type { CarCreateDto } from '../types';
import { CAR_BRANDS, CAR_CATEGORIES } from '../types';
import { useAuth } from '../context/AuthContext';

const INITIAL: CarCreateDto = {
  title: '',
  description: '',
  category: 1,
  brand: 1,
  price: 0,
  year: new Date().getFullYear(),
  mileage: 0,
  color: '',
  imagePath1: '',
  imagePath2: '',
  imagePath3: '',
};

export function CreateCarPage() {
  const { user } = useAuth();
  const [form, setForm] = useState<CarCreateDto>(INITIAL);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  if (user == null) return <Navigate to="/login" />;

  function onChange(e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement>) {
    const { name, value } = e.target;
    setForm((f) => ({
      ...f,
      [name]: ['category', 'brand', 'price', 'year', 'mileage'].includes(name)
        ? Number(value)
        : value,
    }));
  }

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setError(null);
    setLoading(true);
    try {
      const res = await carsApi.create(form);
      navigate(`/car/${res.id}`);
    } catch (e: unknown) {
      setError(e instanceof Error ? e.message : 'Failed to create listing');
    } finally {
      setLoading(false);
    }
  }

  return (
    <main className="page auth-page">
      <form className="auth-form wide-form" onSubmit={handleSubmit}>
        <h2>Post a Car Ad</h2>
        {error && <p className="form-error">{error}</p>}

        <label>Title *
          <input name="title" value={form.title} onChange={onChange} required maxLength={100} />
        </label>

        <label>Description
          <textarea name="description" value={form.description} onChange={onChange} rows={4} />
        </label>

        <div className="form-row">
          <label>Brand *
            <select name="brand" value={form.brand} onChange={onChange}>
              {Object.entries(CAR_BRANDS).map(([k, v]) => (
                <option key={k} value={k}>{v}</option>
              ))}
            </select>
          </label>

          <label>Category *
            <select name="category" value={form.category} onChange={onChange}>
              {Object.entries(CAR_CATEGORIES).map(([k, v]) => (
                <option key={k} value={k}>{v}</option>
              ))}
            </select>
          </label>
        </div>

        <div className="form-row">
          <label>Price ($) *
            <input name="price" type="number" value={form.price} onChange={onChange} min={1} required />
          </label>
          <label>Year *
            <input name="year" type="number" value={form.year} onChange={onChange} min={1900} max={2026} required />
          </label>
        </div>

        <div className="form-row">
          <label>Mileage (km)
            <input name="mileage" type="number" value={form.mileage} onChange={onChange} min={0} />
          </label>
          <label>Color
            <input name="color" value={form.color} onChange={onChange} maxLength={50} />
          </label>
        </div>

        <label>Photo URL 1
          <input name="imagePath1" value={form.imagePath1 ?? ''} onChange={onChange} />
        </label>
        <label>Photo URL 2
          <input name="imagePath2" value={form.imagePath2 ?? ''} onChange={onChange} />
        </label>
        <label>Photo URL 3
          <input name="imagePath3" value={form.imagePath3 ?? ''} onChange={onChange} />
        </label>

        <button className="btn btn-primary" type="submit" disabled={loading}>
          {loading ? 'Posting...' : 'Post Ad'}
        </button>
      </form>
    </main>
  );
}
