import React, { useEffect } from 'react'
import { useNavigate, useLocation } from 'react-router-dom'
import './Header.css'

function Header() {
  const navigate = useNavigate()
  const location = useLocation()
  
  useEffect(() => {
    const loadUser = () => {
      try {
        const userData = localStorage.getItem('user')
        if (userData) {
          // Данные пользователя получаем напрямую из localStorage при проверке прав
        }
      } catch (error) {
        console.error('Ошибка загрузки пользователя в Header:', error)
      }
    }
    
    loadUser()
    
    // Обработчик изменений в localStorage
    const handleStorageChange = (e) => {
      if (e.key === 'user') {
        loadUser()
      }
    }
    
    window.addEventListener('storage', handleStorageChange)
    
    return () => {
      window.removeEventListener('storage', handleStorageChange)
    }
  }, [])

  const handleLogout = () => {
    localStorage.removeItem('token')
    localStorage.removeItem('user')
    navigate('/login')
  }

  const isActive = (path) => {
    return location.pathname === path ? 'active' : ''
  }

  const hasAccess = (section) => {
    const userData = localStorage.getItem('user');
    let position = '';
    let role = '';
    
    if (userData) {
      try {
        const parsedUser = JSON.parse(userData);
        position = parsedUser.position ? parsedUser.position.toLowerCase() : '';
        role = parsedUser.role ? parsedUser.role.toLowerCase() : '';
      } catch (e) {
        console.error('Ошибка парсинга пользователя:', e);
      }
    }
    
    switch(section) {
      case 'menu':
        return true
      case 'orders':
        return true
      case 'purchases':
        return position.includes('повар') || 
               position.includes('менеджер') || 
               position.includes('manager') ||
               position.includes('шеф') ||
               role.includes('повар') || 
               role.includes('менеджер') ||
               role.includes('manager') ||
               role.includes('шеф') 
      case 'reports':
        return position.includes('менеджер') || 
               position.includes('manager') ||
               role.includes('менеджер') ||
               role.includes('manager')
      default:
        return false
    }
  }

  return (
    <header className="header">
      <div className="header-container">
        <div className="nav">
          {hasAccess('menu') && (
            <button 
              className={`nav-button ${isActive('/menu')}`}
              onClick={() => navigate('/menu')}
            >
              Меню
            </button>
          )}
          
          {hasAccess('orders') && (
            <button 
              className={`nav-button ${isActive('/orders')}`}
              onClick={() => navigate('/orders')}
            >
              Заказы
            </button>
          )}
          
          {hasAccess('purchases') && (
            <button 
              className={`nav-button ${isActive('/purchases')}`}
              onClick={() => navigate('/purchases')}
            >
              Закупки
            </button>
          )}
          
          {hasAccess('reports') && (
            <button 
              className={`nav-button ${isActive('/reports')}`}
              onClick={() => navigate('/reports')}
            >
              Отчеты
            </button>
          )}
        </div>
        
        <div className="user-section">
          <button onClick={handleLogout} className="logout-btn">
            Выйти
          </button>
        </div>
      </div>
    </header>
  )
}

export default Header