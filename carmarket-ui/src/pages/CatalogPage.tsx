import { useState, useEffect } from 'react';
import { carsApi } from '../api/cars';
import { CarCard } from '../components/CarCard';
import type { CarDto } from '../types';
import { CAR_BRANDS, CAR_CATEGORIES } from '../types';

export function CatalogPage() {
  const [cars, setCars] = useState<CarDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [search, setSearch] = useState('');
  const [filterCategory, setFilterCategory] = useState<number | null>(null);
  const [filterBrand, setFilterBrand] = useState<number | null>(null);

  function loadCars() {
    setLoading(true);
    carsApi.getAll()
      .then(setCars)
      .catch((e) => setError(e.message))
      .finally(() => setLoading(false));
  }

  useEffect(() => { loadCars(); }, []);

  const filtered = cars.filter((c) => {
    const matchSearch = c.title.toLowerCase().includes(search.toLowerCase()) ||
      CAR_BRANDS[c.brand]?.toLowerCase().includes(search.toLowerCase());
    const matchCat = filterCategory === null || c.category === filterCategory;
    const matchBrand = filterBrand === null || c.brand === filterBrand;
    return matchSearch && matchCat && matchBrand;
  });

  return (
    <main className="page">
      <section className="hero">
        <h1>Find Your Perfect Car</h1>
        <p>Browse thousands of listings from trusted sellers</p>
      </section>

      <section className="filters">
        <input
          className="search-input"
          placeholder="Search by title or brand..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
        />
        <div className="filter-buttons">
          <button
            className={`btn ${filterCategory === null ? 'btn-primary' : 'btn-outline'}`}
            onClick={() => setFilterCategory(null)}
          >All</button>
          {Object.entries(CAR_CATEGORIES).map(([k, v]) => (
            <button
              key={k}
              className={`btn ${filterCategory === Number(k) ? 'btn-primary' : 'btn-outline'}`}
              onClick={() => setFilterCategory(filterCategory === Number(k) ? null : Number(k))}
            >{v}</button>
          ))}
        </div>
        <div className="filter-buttons">
          {Object.entries(CAR_BRANDS).map(([k, v]) => (
            <button
              key={k}
              className={`btn ${filterBrand === Number(k) ? 'btn-primary' : 'btn-outline'}`}
              onClick={() => setFilterBrand(filterBrand === Number(k) ? null : Number(k))}
            >{v}</button>
          ))}
        </div>
        <p className="count">{filtered.length} listing{filtered.length !== 1 ? 's' : ''} found</p>
      </section>

      {loading && <p className="state-msg">Loading...</p>}
      {error && <p className="state-msg error">Error: {error}</p>}
      {!loading && !error && filtered.length === 0 && (
        <p className="state-msg">No listings found.</p>
      )}

      <section className="car-grid">
        {filtered.map((car) => (
          <CarCard key={car.id} car={car} onDeleted={loadCars} />
        ))}
      </section>
    </main>
  );
}
