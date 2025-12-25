// pages/Menu/MenuPage.jsx
import React, { useState, useEffect } from 'react'
import { useNavigate } from 'react-router-dom'
import Header from '../../components/layout/Header'
import DishCard from '../../components/menu/DishCard/DishCard'
import Cart from '../../components/menu/Cart/Cart'
import DishDetail from '../../components/menu/DishDetail/DishDetail'
import './MenuPage.css'
import { api } from '../../services/api'

function MenuPage() {
  const navigate = useNavigate()
  const [dishes, setDishes] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [selectedDish, setSelectedDish] = useState(null)
  const [cart, setCart] = useState([])
  const [showCart, setShowCart] = useState(false)
  const [employeeId, setEmployeeId] = useState(null)

  useEffect(() => {
    // Получаем employeeId из localStorage
    const userData = localStorage.getItem('user')
    if (userData) {
      try {
        const user = JSON.parse(userData)
        setEmployeeId(user.id || user.Id || 1)
      } catch (e) {
        console.error('Ошибка парсинга данных пользователя:', e)
        setEmployeeId(1)
      }
    }

    // Загружаем блюда
    loadDishes()
  }, [])

  const loadDishes = async () => {
    try {
      setLoading(true)
      const data = await api.getAvailableDishes()
      setDishes(data)
    } catch (err) {
      console.error('Ошибка загрузки блюд:', err)
      setError('Не удалось загрузить меню')
    } finally {
      setLoading(false)
    }
  }

  const handleDishClick = (dish) => {
    setSelectedDish(dish)
  }

  const handleAddToCart = (dish, quantity = 1) => {
    const existingItem = cart.find(item => item.dish.id === dish.id)
    
    if (existingItem) {
      setCart(cart.map(item =>
        item.dish.id === dish.id
          ? { ...item, quantity: item.quantity + quantity }
          : item
      ))
    } else {
      setCart([...cart, { dish, quantity }])
    }
  }

  const handleUpdateQuantity = (dishId, newQuantity) => {
    if (newQuantity <= 0) {
      handleRemoveFromCart(dishId)
    } else {
      setCart(cart.map(item =>
        item.dish.id === dishId
          ? { ...item, quantity: newQuantity }
          : item
      ))
    }
  }

  const handleRemoveFromCart = (dishId) => {
    setCart(cart.filter(item => item.dish.id !== dishId))
  }

  const handleClearCart = () => {
    setCart([])
  }

  const handleCreateOrder = async (tableNumber) => {
    if (!employeeId) {
      alert('Ошибка: сотрудник не найден')
      return
    }

    if (!tableNumber || tableNumber < 1) {
      alert('Пожалуйста, введите корректный номер стола')
      return
    }

    try {
      // Подготавливаем данные для заказа
      const orderData = {
        tableNumber: parseInt(tableNumber),
        
        items: cart.map(item => ({
          dishId: item.dish.id,
          quantity: item.quantity
        }))
      }

      console.log('Отправляем заказ:', orderData)

      // Отправляем заказ
      const response = await api.createOrder(orderData, employeeId)
      
      alert(`Заказ успешно создан! Номер заказа: ${response.id}`)
      handleClearCart()
      setShowCart(false)
      
      // Перенаправляем на страницу заказов
      navigate('/orders')
      
    } catch (err) {
      console.error('Ошибка создания заказа:', err)
      alert(`Ошибка создания заказа: ${err.message}`)
    }
  }

  const calculateTotal = () => {
    return cart.reduce((total, item) => total + (item.dish.price * item.quantity), 0)
  }

  const getCartItemCount = () => {
    return cart.reduce((total, item) => total + item.quantity, 0)
  }

  if (loading) {
    return (
      <div className="menu-page">
        <Header />
        <div className="loading-container">
          <div className="spinner"></div>
          <p>Загрузка меню...</p>
        </div>
      </div>
    )
  }

  if (error) {
    return (
      <div className="menu-page">
        <Header />
        <div className="error-container">
          <p>{error}</p>
          <button onClick={loadDishes} className="retry-btn">Повторить</button>
        </div>
      </div>
    )
  }

  return (
    <div className="menu-page">
      <Header />
      
      <main className="menu-content">
        <div className="menu-container">
          {/* Плавающая кнопка корзины */}
          <button 
            className="cart-floating-btn"
            onClick={() => setShowCart(true)}
          >
            <span className="cart-icon">🛒</span>
            {cart.length > 0 && (
              <span className="cart-count-badge">{getCartItemCount()}</span>
            )}
          </button>

          {/* Основная область с блюдами */}
          <div className="menu-main">
            {/* Заголовок */}
            <div className="menu-header">
              <h1>Наше меню</h1>
              
            </div>

            {/* Сетка блюд */}
            <div className="dishes-grid">
              {dishes.map(dish => (
                <DishCard
                  key={dish.id}
                  dish={dish}
                  onClick={() => handleDishClick(dish)}
                  onAddToCart={() => handleAddToCart(dish, 1)}
                />
              ))}
            </div>

            {/* Детали выбранного блюда */}
            {selectedDish && (
              <DishDetail
                dish={selectedDish}
                onClose={() => setSelectedDish(null)}
                onAddToCart={() => handleAddToCart(selectedDish, 1)}
              />
            )}
          </div>
        </div>
      </main>

      {/* Всплывающая корзина по центру */}
      {showCart && (
        <div className="cart-modal-overlay" onClick={() => setShowCart(false)}>
          <div className="cart-modal-container" onClick={(e) => e.stopPropagation()}>
            <Cart
              items={cart}
              total={calculateTotal()}
              onUpdateQuantity={handleUpdateQuantity}
              onRemoveItem={handleRemoveFromCart}
              onClearCart={handleClearCart}
              onCreateOrder={handleCreateOrder}
            />
          </div>
        </div>
      )}
    </div>
  )
}

export default MenuPage