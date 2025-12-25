// components/menu/Cart/Cart.jsx
import React, { useState } from 'react'
import './Cart.css'

function Cart({ items, total, onUpdateQuantity, onRemoveItem, onClearCart, onCreateOrder }) {
  const [tableNumber, setTableNumber] = useState('')
  const [showOrderModal, setShowOrderModal] = useState(false)

  const handleOrderSubmit = () => {
    if (items.length === 0) {
      alert('Корзина пуста')
      return
    }
    
    if (!tableNumber || tableNumber < 1) {
      alert('Пожалуйста, введите корректный номер стола')
      return
    }
    
    onCreateOrder(parseInt(tableNumber))
    setShowOrderModal(false)
    setTableNumber('')
  }

  if (items.length === 0) {
    return (
      <div className="cart">
        <div className="cart-header">
          <h3>Корзина</h3>
          <span className="cart-count">0</span>
        </div>
        
        <div className="empty-cart">
          <div className="empty-icon">🛒</div>
          <p>Корзина пуста</p>
          <p className="empty-hint">Выберите блюда из меню</p>
        </div>
      </div>
    )
  }

  return (
    <div className="cart">
      <div className="cart-header">
        <h3>Корзина</h3>
        <span className="cart-count">{items.length}</span>
      </div>
      
      <div className="cart-items">
        {items.map((item, index) => (
          <div key={`${item.dish.id}-${index}`} className="cart-item">
            <div className="item-info">
              <h4 className="item-name">{item.dish.name}</h4>
              <p className="item-price">{item.dish.priceFormatted || `${item.dish.price} ₽`}</p>
            </div>
            
            <div className="item-controls">
              <div className="quantity-control">
                <button 
                  className="quantity-btn minus"
                  onClick={() => onUpdateQuantity(item.dish.id, item.quantity - 1)}
                >
                  -
                </button>
                <span className="quantity">{item.quantity}</span>
                <button 
                  className="quantity-btn plus"
                  onClick={() => onUpdateQuantity(item.dish.id, item.quantity + 1)}
                >
                  +
                </button>
              </div>
              
              <div className="item-total">
                {item.dish.price * item.quantity} ₽
              </div>
              
              <button 
                className="remove-btn"
                onClick={() => onRemoveItem(item.dish.id)}
              >
                ×
              </button>
            </div>
          </div>
        ))}
      </div>
      
      <div className="cart-summary">
        <div className="total-line">
          <span>Итого:</span>
          <span className="total-amount">{total} ₽</span>
        </div>
        
        <button 
          className="order-btn"
          onClick={() => setShowOrderModal(true)}
        >
          Оформить заказ
        </button>
        
        <button 
          className="clear-btn"
          onClick={onClearCart}
        >
          Очистить корзину
        </button>
      </div>
      
      {showOrderModal && (
        <div className="order-modal-overlay" onClick={() => setShowOrderModal(false)}>
          <div className="order-modal" onClick={(e) => e.stopPropagation()}>
            <h3>Оформление заказа</h3>
            <p>Введите номер стола:</p>
            
            <div className="table-input-container">
              <input
                type="number"
                min="1"
                max="50"
                value={tableNumber}
                onChange={(e) => setTableNumber(e.target.value)}
                placeholder="Номер стола"
                className="table-input"
                autoFocus
              />
            </div>
            
            <div className="modal-summary">
              <p><strong>Блюд:</strong> {items.length} позиций</p>
              <p><strong>Сумма:</strong> {total} ₽</p>
            </div>
            
            <div className="modal-actions">
              <button 
                className="modal-btn cancel"
                onClick={() => setShowOrderModal(false)}
              >
                Отмена
              </button>
              <button 
                className="modal-btn confirm"
                onClick={handleOrderSubmit}
              >
                Подтвердить
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  )
}

export default Cart