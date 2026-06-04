import { useState } from 'react';
import { Link } from 'react-router-dom';
import type { CarDto } from '../types';
import { CAR_BRANDS, CAR_CATEGORIES } from '../types';
import { useAuth } from '../context/AuthContext';
import { carsApi } from '../api/cars';

interface Props {
  car: CarDto;
  onDeleted?: () => void;
}

export function CarCard({ car, onDeleted }: Props) {
  const { isAdmin } = useAuth();
  const [liked, setLiked] = useState(false);
  const img = car.imagePath1 || 'https://placehold.co/400x250?text=No+Photo';

  async function handleDelete() {
    if (!confirm('Delete this listing?')) return;
    try {
      await carsApi.delete(car.id);
      onDeleted?.();
    } catch (e) {
      alert('Failed to delete listing');
    }
  }

  return (
    <div className="car-card">
      <Link to={`/car/${car.id}`}>
        <img src={img} alt={car.title} className="car-card-img" />
      </Link>
      <div className="car-card-body">
        <Link to={`/car/${car.id}`} className="car-card-title">{car.title}</Link>
        <div className="car-card-meta">
          <span>{CAR_BRANDS[car.brand]}</span>
          <span>·</span>
          <span>{CAR_CATEGORIES[car.category]}</span>
          <span>·</span>
          <span>{car.year}</span>
        </div>
        <div className="car-card-info">
          <span>{car.mileage.toLocaleString()} km</span>
          <span>{car.color}</span>
        </div>
        <div className="car-card-footer">
          <strong className="car-card-price">${car.price.toLocaleString()}</strong>
          <button
            onClick={() => setLiked((v) => !v)}
            style={{ color: liked ? 'red' : 'grey', background: 'none', border: 'none', cursor: 'pointer', fontSize: '1rem' }}
          >
            {liked ? '♥ Liked' : '♡ Like'}
          </button>
          {isAdmin && (
            <button className="btn btn-danger btn-sm" onClick={handleDelete}>
              Delete
            </button>
          )}
        </div>
      </div>
    </div>
  );
}
