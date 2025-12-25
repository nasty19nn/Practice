// src/pages/Reports/ReportsPage.jsx
import React, { useState } from 'react';
import Header from '../../components/layout/Header';
import './ReportsPage.css';
import { api } from '../../services/api';

function ReportsPage() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const [activeReport, setActiveReport] = useState(null);
  const [showDevMessage, setShowDevMessage] = useState(false);
  
  // Данные отчетов
  const [revenueData, setRevenueData] = useState(null);
  const [ingredientsToRestock, setIngredientsToRestock] = useState([]);
  const [zeroSalesDishes, setZeroSalesDishes] = useState([]);

  // Обработчик выбора отчета
  const handleReportSelect = async (reportType) => {
    setActiveReport(reportType);
    setError('');
    setShowDevMessage(false);
    
    switch (reportType) {
      case 'popularity': {
        // Показываем сообщение о разработке
        setShowDevMessage(true);
        return;
      }
        
      case 'revenue': {
        setLoading(true);
        try {
          console.log('💰 Формируем отчет по выручке...');
          const endDate = new Date();
          const startDate = new Date();
          startDate.setDate(startDate.getDate() - 30);
          const revenueResponse = await api.getTotalRevenue(
            startDate.toISOString().split('T')[0],
            endDate.toISOString().split('T')[0]
          );
          setRevenueData(revenueResponse);
        } catch (err) {
          console.error('❌ Ошибка формирования отчета:', err);
          setError(err.message || 'Не удалось сформировать отчет');
        } finally {
          setLoading(false);
        }
        break;
      }
        
      case 'ingredients': {
        setLoading(true);
        try {
          console.log('🥦 Формируем отчет по ингредиентам...');
          const ingredientsResponse = await api.getIngredientsToRestock();
          if (Array.isArray(ingredientsResponse)) {
            setIngredientsToRestock(ingredientsResponse.slice(0, 20));
          } else {
            setIngredientsToRestock([]);
          }
        } catch (err) {
          console.error('❌ Ошибка формирования отчета:', err);
          setError(err.message || 'Не удалось сформировать отчет');
        } finally {
          setLoading(false);
        }
        break;
      }
        
      case 'zeroSales': {
        setLoading(true);
        try {
          console.log('📉 Формируем отчет блюд без продаж...');
          const zeroSalesResponse = await api.getDishesWithZeroSales();
          if (zeroSalesResponse && zeroSalesResponse.Dishes) {
            setZeroSalesDishes(zeroSalesResponse.Dishes.slice(0, 15));
          } else {
            setZeroSalesDishes([]);
          }
        } catch (err) {
          console.error('❌ Ошибка формирования отчета:', err);
          setError(err.message || 'Не удалось сформировать отчет');
        } finally {
          setLoading(false);
        }
        break;
      }
        
      default:
        break;
    }
  };

  const formatCurrency = (amount) => {
    if (!amount && amount !== 0) return '0 ₽';
    const numAmount = Number(amount);
    if (isNaN(numAmount)) return '0 ₽';
    
    return new Intl.NumberFormat('ru-RU', {
      minimumFractionDigits: 0,
      maximumFractionDigits: 0
    }).format(numAmount) + ' ₽';
  };

  return (
    <div className="reports-page">
      <Header />
      
      <main className="reports-content">
        <div className="reports-container">
          {/* Заголовок */}
          <div className="reports-header">
            <h1>Отчеты</h1>
            <p className="reports-subtitle">Формирование аналитических отчетов</p>
          </div>

          {/* Кнопки отчетов */}
          <div className="report-buttons">
            <button 
              className={`report-btn ${activeReport === 'popularity' ? 'active' : ''}`}
              onClick={() => handleReportSelect('popularity')}
            >
              <span className="report-icon">📈</span>
              <span className="report-label">Статистика популярности</span>
            </button>
            
            <button 
              className={`report-btn ${activeReport === 'revenue' ? 'active' : ''}`}
              onClick={() => handleReportSelect('revenue')}
            >
              <span className="report-icon">💰</span>
              <span className="report-label">Статистика по выручке</span>
            </button>
            
            <button 
              className={`report-btn ${activeReport === 'ingredients' ? 'active' : ''}`}
              onClick={() => handleReportSelect('ingredients')}
            >
              <span className="report-icon">🥦</span>
              <span className="report-label">Запасы ингредиентов</span>
            </button>
            
            <button 
              className={`report-btn ${activeReport === 'zeroSales' ? 'active' : ''}`}
              onClick={() => handleReportSelect('zeroSales')}
            >
              <span className="report-icon">📉</span>
              <span className="report-label">Блюда без продаж</span>
            </button>
          </div>

          {error && (
            <div className="error-message">
              <p>⚠️ {error}</p>
              <button onClick={() => handleReportSelect(activeReport)} className="btn btn-retry">
                Попробовать снова
              </button>
            </div>
          )}

          {/* Сообщение о разработке */}
          {showDevMessage && (
            <div className="dev-message">
              <div className="dev-message-content">
                <h3>Все еще в разработке</h3>
                <p>Отчет по популярности блюд находится в разработке.</p>
                <p>Скоро здесь появится статистика по самым популярным и непопулярным блюдам!</p>
                <button 
                  className="btn btn-close"
                  onClick={() => setShowDevMessage(false)}
                >
                  Закрыть
                </button>
              </div>
            </div>
          )}

          {/* Загрузка */}
          {loading && (
            <div className="loading-report">
              <div className="spinner"></div>
              <p>Формирование отчета...</p>
            </div>
          )}

          {/* Отчет по выручке */}
          {!loading && activeReport === 'revenue' && (
            <div className="report-content">
              <h2>Статистика по выручке</h2>
              
              {revenueData ? (
                <div className="revenue-report">
                  <div className="revenue-card">
                    <div className="card-icon">💵</div>
                    <div className="card-content">
                      <h3>Общая выручка</h3>
                      <p className="card-value">
                        {formatCurrency(revenueData.TotalRevenue || revenueData.totalRevenue)}
                      </p>
                      <p className="card-period">за последние 30 дней</p>
                    </div>
                  </div>
                </div>
              ) : !error && (
                <div className="no-data">
                  <p>Нет данных о выручке</p>
                </div>
              )}
            </div>
          )}

          {/* Отчет по ингредиентам */}
          {!loading && activeReport === 'ingredients' && (
            <div className="report-content">
              <h2>Ингредиенты требующие пополнения</h2>
              
              {ingredientsToRestock.length > 0 ? (
                <div className="ingredients-report">
                  <div className="table-container">
                    <table className="report-table">
                      <thead>
                        <tr>
                          <th>Ингредиент</th>
                          <th>Текущий запас</th>
                          <th>Мин. запас</th>
                          <th>Ед. изм.</th>
                          <th>Необходимо</th>
                        </tr>
                      </thead>
                      <tbody>
                        {ingredientsToRestock.map((ingredient, index) => {
                          const name = ingredient.Name || ingredient.name || 'Без названия';
                          const current = ingredient.CurrentStock || ingredient.currentStock || 0;
                          const min = ingredient.MinStock || ingredient.minStock || 10;
                          const unit = ingredient.Unit || ingredient.unit || 'шт';
                          const needed = Math.max(0, min - current);
                          
                          return (
                            <tr key={index}>
                              <td>{name}</td>
                              <td>{current}</td>
                              <td>{min}</td>
                              <td>{unit}</td>
                              <td>
                                <span className="needed-badge">{needed} {unit}</span>
                              </td>
                            </tr>
                          );
                        })}
                      </tbody>
                    </table>
                  </div>
                </div>
              ) : !error && (
                <div className="no-data">
                  <p>Все ингредиенты в достаточном количестве</p>
                </div>
              )}
            </div>
          )}

          {/* Отчет блюд без продаж */}
          {!loading && activeReport === 'zeroSales' && (
            <div className="report-content">
              <h2>Блюда без продаж</h2>
              
              {zeroSalesDishes.length > 0 ? (
                <div className="zero-sales-report">
                  <div className="table-container">
                    <table className="report-table">
                      <thead>
                        <tr>
                          <th>Название блюда</th>
                          <th>Цена</th>
                          <th>Продано порций</th>
                        </tr>
                      </thead>
                      <tbody>
                        {zeroSalesDishes.map((dish, index) => (
                          <tr key={index}>
                            <td>{dish.Name || dish.name || 'Без названия'}</td>
                            <td>{formatCurrency(dish.Price || dish.price || 0)}</td>
                            <td>0</td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </div>
              ) : !error && (
                <div className="no-data">
                  <p>Все блюда имеют продажи</p>
                </div>
              )}
            </div>
          )}

          {/* Сообщение, если отчет не выбран */}
          {!loading && !activeReport && !showDevMessage && !error && (
            <div className="report-placeholder">
              <div className="placeholder-icon">📊</div>
              <h3>Выберите тип отчета</h3>
              <p>Нажмите на одну из кнопок выше, чтобы сформировать отчет</p>
            </div>
          )}
        </div>
      </main>
    </div>
  );
}

export default ReportsPage;