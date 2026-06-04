import { useState, useEffect } from 'react';
import { useParams, Link } from 'react-router-dom';
import { carsApi } from '../api/cars';
import type { CarDto } from '../types';
import { CAR_BRANDS, CAR_CATEGORIES } from '../types';

export function CarDetailPage() {
  const { id } = useParams<{ id: string }>();
  const [car, setCar] = useState<CarDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [activeImg, setActiveImg] = useState(0);

  useEffect(() => {
    if (!id) return;
    carsApi.getById(Number(id))
      .then(setCar)
      .catch((e) => setError(e.message))
      .finally(() => setLoading(false));
  }, [id]);

  if (loading) return <p className="state-msg">Loading...</p>;
  if (error) return <p className="state-msg error">Error: {error}</p>;
  if (!car) return <p className="state-msg">Car not found.</p>;

  const images = [car.imagePath1, car.imagePath2, car.imagePath3]
    .filter(Boolean) as string[];
  const displayImg = images[activeImg] || 'https://placehold.co/800x500?text=No+Photo';

  return (
    <main className="page detail-page">
      <Link to="/" className="back-link">← Back to catalog</Link>

      <div className="detail-grid">
        <div className="detail-gallery">
          <img src={displayImg} alt={car.title} className="detail-img-main" />
          {images.length > 1 && (
            <div className="detail-thumbs">
              {images.map((img, i) => (
                <img
                  key={i}
                  src={img}
                  alt=""
                  className={`detail-thumb ${i === activeImg ? 'active' : ''}`}
                  onClick={() => setActiveImg(i)}
                />
              ))}
            </div>
          )}
        </div>

        <div className="detail-info">
          <h1>{car.title}</h1>
          <p className="detail-price">${car.price.toLocaleString()}</p>

          <div className="detail-specs">
            <div className="spec-row"><span>Brand</span><strong>{CAR_BRANDS[car.brand]}</strong></div>
            <div className="spec-row"><span>Category</span><strong>{CAR_CATEGORIES[car.category]}</strong></div>
            <div className="spec-row"><span>Year</span><strong>{car.year}</strong></div>
            <div className="spec-row"><span>Mileage</span><strong>{car.mileage.toLocaleString()} km</strong></div>
            <div className="spec-row"><span>Color</span><strong>{car.color}</strong></div>
          </div>

          {car.description && (
            <div className="detail-desc">
              <h3>Description</h3>
              <p>{car.description}</p>
            </div>
          )}

          <p className="detail-meta">Posted: {new Date(car.createdAt).toLocaleDateString()}</p>
        </div>
      </div>
    </main>
  );
}
