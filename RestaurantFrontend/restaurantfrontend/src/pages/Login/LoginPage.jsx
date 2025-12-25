import React, { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { api, API_BASE_URL } from '../../services/api'
import './LoginPage.css'

function LoginPage() {
  const [login, setLogin] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [isLoading, setIsLoading] = useState(false)
  const [showApiInfo, setShowApiInfo] = useState(false)
  const [showTestCredentials, setShowTestCredentials] = useState(false)
  const navigate = useNavigate()

  const handleSubmit = async (e) => {
    e.preventDefault()
    setError('')
    setIsLoading(true)

    try {
      console.log('Попытка входа с:', { login, password })
      
      // Пробуем подключиться к вашему C# API
      const response = await api.login({ 
        login: login.trim(),
        password: password.trim()
      })
      
      console.log('Успешный вход! Ответ API:', response)
      
      // Сохраняем данные пользователя
      localStorage.setItem('token', response.token || 'api-token')
      localStorage.setItem('user', JSON.stringify(response.user || response))
      
      // Переходим на главную
      navigate('/dashboard')
      
    } catch (err) {
      console.error('Ошибка входа через API:', err)
      
      // Просто показываем ошибку без резервных тестовых данных
      setError(`Ошибка входа: ${err.message || 'Неверный логин или пароль'}`)
    } finally {
      setIsLoading(false)
    }
  }

  return (
    <div className="login-page">
      <div className="login-container">
        {/* 
          Добавляем класс expanded только при показе тестовых данных,
          так как информация об API занимает мало места
        */}
        <div className={`login-card ${showTestCredentials ? 'expanded' : ''}`}>
          <div className="login-header">
            <h2>Ресторан</h2>
            <p>Система управления рестораном</p>
            
            <div className="api-btn-wrapper">
              <button 
                className="api-info-btn"
                type="button"
                onClick={() => setShowApiInfo(!showApiInfo)}
                title="Показать информацию о подключении"
              >
                <span className="info-icon">ℹ️</span>
                <span>Информация о системе</span>
              </button>
            </div>
            
            {showApiInfo && (
              <div className="api-info-details">
                <div className="api-info-content">
                  <h4>Техническая информация:</h4>
                  <p><strong>API сервер:</strong> {API_BASE_URL}</p>
                  <p><strong>Статус:</strong> {isLoading ? 'Проверка...' : 'Готов к работе'}</p>
                  <p><strong>Текущее время:</strong> {new Date().toLocaleTimeString()}</p>
                </div>
              </div>
            )}
          </div>

          <form className="login-form" onSubmit={handleSubmit}>
            <div className="form-group">
              <label htmlFor="login">Логин</label>
              <input
                id="login"
                type="text"
                value={login}
                onChange={(e) => setLogin(e.target.value)}
                placeholder="Введите ваш логин"
                required
                disabled={isLoading}
              />
            </div>

            <div className="form-group">
              <label htmlFor="password">Пароль</label>
              <input
                id="password"
                type="password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                placeholder="Введите ваш пароль"
                required
                disabled={isLoading}
              />
            </div>

            {error && (
              <div className="error-message">
                {error}
              </div>
            )}

            <button 
              type="submit" 
              className="login-button"
              disabled={isLoading}
            >
              {isLoading ? (
                <>
                  <span className="spinner"></span>
                  Вход...
                </>
              ) : 'Войти в систему'}
            </button>

            <div className="test-credentials-toggle">
              <button 
                className="toggle-btn"
                type="button"
                onClick={() => setShowTestCredentials(!showTestCredentials)}
              >
                <span className={`chevron ${showTestCredentials ? 'open' : ''}`}>▼</span>
                Тестовые учетные записи
              </button>
              
              {showTestCredentials && (
                <div className="test-credentials show">
                  <h4>Тестовые учетные записи:</h4>
                  <div className="credentials-grid">
                    <div className="credential-group">
                      <h5>Менеджер:</h5>
                      <ul>
                        <li><strong>Логин:</strong> test.men</li>
                        <li><strong>Пароль:</strong> men</li>
                        <li><em>Права: полный доступ ко всем разделам</em></li>
                      </ul>
                    </div>
                    
                    <div className="credential-group">
                      <h5>Шеф-повар:</h5>
                      <ul>
                        <li><strong>Логин:</strong> test.povar</li>
                        <li><strong>Пароль:</strong> povar</li>
                        <li><em>Права: меню, заказы, закупки</em></li>
                      </ul>
                    </div>
                    
                    <div className="credential-group">
                      <h5>Официант:</h5>
                      <ul>
                        <li><strong>Логин:</strong> test.ofik</li>
                        <li><strong>Пароль:</strong> ofik</li>
                        <li><em>Права: создание и просмотр заказов</em></li>
                      </ul>
                    </div>
                  </div>
                </div>
              )}
            </div>
          </form>
        </div>
      </div>
    </div>
  )
}

export default LoginPage