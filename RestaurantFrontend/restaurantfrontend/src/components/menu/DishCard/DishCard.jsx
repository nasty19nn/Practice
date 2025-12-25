// components/menu/DishCard/DishCard.jsx
import React from 'react'
import './DishCard.css'

function DishCard({ dish, onClick, onAddToCart }) {
  const isAvailable = dish.isAvailable !== false
    
  return (
    <div 
      className={`dish-card ${!isAvailable ? 'unavailable' : ''}`}
      onClick={onClick}
    >
      <div className="dish-image">
        <div className="image-placeholder">
          <span className="dish-emoji">🍝</span>
        </div>
      </div>
      
      <div className="dish-info">
        <h3 className="dish-name">{dish.name}</h3>
        <p className="dish-price">{dish.priceFormatted || `${dish.price} ₽`}</p>
        
        <div className="dish-availability">
          <span className={`availability-dot ${isAvailable ? 'available' : 'unavailable'}`}></span>
          <span className="availability-text">
            {isAvailable ? 'В наличии' : 'Нет в наличии'}
          </span>
        </div>
      </div>
      
      {isAvailable && (
        <button 
          className="add-to-cart-btn"
          onClick={(e) => {
            e.stopPropagation()
            onAddToCart()
          }}
        >
          Добавить
        </button>
      )}
    </div>
  )
}

export default DishCard