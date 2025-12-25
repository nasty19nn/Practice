import React from 'react'
import Header from '../../components/layout/Header'
import './DashboardPage.css'

function DashboardPage() {
  // Получаем пользователя из localStorage
  const userData = localStorage.getItem('user')
  let user = {}
  
  try {
    user = userData ? JSON.parse(userData) : {}
  } catch (error) {
    console.error('Ошибка парсинга данных пользователя:', error)
    user = {}
  }
  
  // Получаем имя пользователя
  const getUserName = () => {
    if (!user) return 'Сотрудник'
    
    // Пробуем получить имя в порядке приоритета
    return user.fullName || 
           user.name || 
           `${user.firstName || ''} ${user.lastName || ''}`.trim() ||
           user.login ||
           'Сотрудник'
  }

  // Получаем должность ТАК ЖЕ как в Header компоненте
  const getEmployeePosition = () => {
    if (!user) return 'Сотрудник'
    
    // Точно такая же логика как в Header
    return user.position || user.role || 'Сотрудник'
  }

  const userName = getUserName()
  const employeePosition = getEmployeePosition()

  return (
    <div className="dashboard-page">
      <Header />
      
      <main className="main-content">
        <div className="container">
          <div className="welcome-section">
            <h1>
              Добро пожаловать,{' '}
              <span className="user-name">{userName}</span>
            </h1>
            
            <div className="user-info">
              <p>Ваша должность: <strong>{employeePosition}</strong></p>
            </div>
            
            <div className="info-cards">
              <div className="info-card">
                <h3>Информация о системе:</h3>
                <ul>
                  <li>Вы вошли как: {employeePosition}</li>
                  <li>Доступные разделы зависят от вашей должности</li>
                  <li>Для навигации используйте кнопки в шапке</li>
                </ul>
              </div>
              
              <div className="info-card">
                <h3>Доступные действия:</h3>
                <ul>
                  {employeePosition.includes('Менеджер') && (
                    <>
                      <li>📊 Просмотр отчетов</li>
                      <li>👥 Управление сотрудниками</li>
                      <li>📦 Управление заявками</li>
                    </>
                  )}
                  {employeePosition.includes('Повар') && (
                    <>
                      <li>👨‍🍳 Управление меню</li>
                      <li>📦 Создание заявок на закупки</li>
                      <li>📋 Просмотр заказов</li>
                    </>
                  )}
                  {employeePosition.includes('Официант') && (
                    <>
                      <li>📋 Создание заказов</li>
                      <li>🍽️ Просмотр меню</li>
                    </>
                  )}
                </ul>
              </div>
            </div>
          </div>
        </div>
      </main>
    </div>
  )
}

export default DashboardPage