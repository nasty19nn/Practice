// src/pages/Orders/OrdersPage.jsx
import React, { useState, useEffect, useCallback } from 'react';
import { useNavigate } from 'react-router-dom';
import Header from '../../components/layout/Header';
import './OrdersPage.css';
import { api } from '../../services/api';

function OrdersPage() {
  const navigate = useNavigate();
  const [orders, setOrders] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [employeeId, setEmployeeId] = useState(null);
  const [selectedOrder, setSelectedOrder] = useState(null);
  const [showDetails, setShowDetails] = useState(false);
  const [activeTab, setActiveTab] = useState('все');
  const [processing, setProcessing] = useState(false); // Новое состояние для отслеживания операций

  const loadOrders = useCallback(async () => {
    try {
      const data = await api.getOrders();
      
      // Сортировка по дате (новые сверху)
      data.sort((a, b) => {
        const dateA = a.дата_заказа || a.date || a.orderDate || a.дата;
        const dateB = b.дата_заказа || b.date || b.orderDate || b.дата;
        return new Date(dateB || 0) - new Date(dateA || 0);
      });
      
      setOrders(data);
      setError('');
    } catch (err) {
      console.error('Ошибка загрузки заказов:', err);
      setError('Не удалось загрузить заказы');
    }
  }, []);

  // Функция для получения позиций заказа
  const getOrderDetails = useCallback(async (orderId) => {
    try {
      // Пробуем разные варианты API
      try {
        const items = await api.getOrderItems(orderId);
        console.log('Позиции через getOrderItems:', items);
        return items;
      } catch (err1) {
        console.log('Первый вариант не сработал, пробуем второй...', err1);
        
        try {
          const items = await api.getOrderItems2(orderId);
          console.log('Позиции через getOrderItems2:', items);
          return items;
        } catch (err2) {
          console.log('Второй вариант не сработал, пробуем третий...', err2);
          
          try {
            const allItems = await api.getAllOrderItems();
            const filteredItems = allItems.filter(item => {
              const itemOrderId = item.orderId || item.OrderId || 
                                 getOrderField(item, 'id', ['ID']);
              return itemOrderId == orderId;
            });
            console.log('Позиции через getAllOrderItems:', filteredItems);
            return filteredItems;
          } catch (err3) {
            console.log('Все варианты API не сработали', err3);
            return [];
          }
        }
      }
    } catch (err) {
      console.error('Ошибка при получении деталей заказа:', err);
      return [];
    }
  }, []);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      await loadOrders();
    } catch (err) {
      console.error('Ошибка загрузки данных:', err);
      setError('Не удалось загрузить данные');
    } finally {
      setLoading(false);
    }
  }, [loadOrders]);

  useEffect(() => {
    const userData = localStorage.getItem('user');
    if (userData) {
      try {
        const user = JSON.parse(userData);
        setEmployeeId(user.id || user.userId || 1);
      } catch (e) {
        console.error('Ошибка парсинга данных пользователя:', e);
        setEmployeeId(1);
      }
    }

    loadData();
    
    const interval = setInterval(() => {
      if (!loading) {
        loadOrders();
      }
    }, 30000);

    return () => clearInterval(interval);
  }, [loadData, loadOrders, loading]);

 // Функция для безопасного получения значения поля
const getOrderField = (order, fieldName, alternativeNames = []) => {
  if (!order) return '';
  
  // Сначала проверяем прямое совпадение
  if (order[fieldName] !== undefined && order[fieldName] !== null) {
    return order[fieldName];
  }
  
  // Проверяем альтернативные имена
  for (const altName of alternativeNames) {
    if (order[altName] !== undefined && order[altName] !== null) {
      return order[altName];
    }
  }
  
  // Если поле "статус", ищем разные варианты написания
  if (fieldName.toLowerCase() === 'статус') {
    // Все возможные варианты названия поля статуса
    const statusFieldVariants = [
      'status', 'Status', 'STATUS',
      'orderStatus', 'order_status', 'OrderStatus',
      'статус', 'Статус', 'СТАТУС',
      'состояние', 'Состояние', 'state', 'State'
    ];
    
    for (const statusField of statusFieldVariants) {
      if (order[statusField] !== undefined && order[statusField] !== null) {
        return order[statusField];
      }
    }
  }
  
  // Регистронезависимый поиск по всем ключам
  const lowerField = fieldName.toLowerCase();
  for (const key in order) {
    if (key.toLowerCase() === lowerField && order[key] !== undefined && order[key] !== null) {
      return order[key];
    }
  }
  
  // Если ничего не нашли, возвращаем пустую строку
  return '';
};

  // Функция для обновления статуса заказа (улучшенная)
  const handleUpdateStatus = useCallback(async (orderId, newStatus, closeModal = true) => {
    if (!employeeId) {
      alert('Ошибка: сотрудник не найден');
      return false;
    }

    if (processing) return false;

    try {
      setProcessing(true);
      await api.updateOrderStatus(orderId, newStatus);
      
      // Обновляем список заказов
      await loadOrders();
      
      // Обновляем выбранный заказ если он открыт
      if (selectedOrder && getOrderField(selectedOrder, 'id') == orderId) {
        const updatedOrder = { ...selectedOrder };
        // Обновляем статус в выбранном заказе
        const statusField = Object.keys(updatedOrder).find(key => 
          ['статус', 'status', 'orderStatus'].includes(key.toLowerCase())
        );
        if (statusField) {
          updatedOrder[statusField] = newStatus;
        }
        setSelectedOrder(updatedOrder);
      }
      
      alert(`Статус заказа #${orderId} изменен на "${getStatusText(newStatus)}"`);
      
      // Закрываем окно только если явно указано
      if (closeModal) {
        setShowDetails(false);
      }
      
      return true;
    } catch (err) {
      console.error('Ошибка обновления статуса:', err);
      alert(`Ошибка: ${err.message}`);
      return false;
    } finally {
      setProcessing(false);
    }
  }, [employeeId, processing, selectedOrder, loadOrders]);

  // Функция для удаления заказа (улучшенная)
  const handleCancelOrder = useCallback(async (orderId, closeModal = true) => {
    if (!employeeId) {
      alert('Ошибка: сотрудник не найден');
      return false;
    }

    if (!window.confirm(`Удалить заказ #${orderId}?`)) {
      return false;
    }

    if (processing) return false;

    try {
      setProcessing(true);
      await api.cancelOrder(orderId, employeeId);
      
      // Обновляем список заказов
      await loadOrders();
      
      alert(`Заказ #${orderId} удален`);
      
      // Закрываем окно если открыто
      if (closeModal) {
        setShowDetails(false);
      }
      
      return true;
    } catch (err) {
      console.error('Ошибка:', err);
      
      // Простая обработка ошибки
      let errorMessage = 'Не удалось удалить заказ';
      if (err.message) {
        try {
          const errorData = JSON.parse(err.message);
          errorMessage = errorData.message || err.message;
        } catch {
          errorMessage = err.message;
        }
      }
      
      alert(`Ошибка: ${errorMessage}`);
      return false;
    } finally {
      setProcessing(false);
    }
  }, [employeeId, processing, loadOrders]);

  // Фильтрация заказов по активной вкладке
  const filteredOrders = orders.filter(order => {
    if (activeTab === 'все') return true;
    const status = getOrderField(order, 'статус', ['status', 'orderStatus']);
    return status?.toLowerCase() === activeTab.toLowerCase();
  });

  const handleViewDetails = async (order) => {
    try {
      const orderId = getOrderField(order, 'id', ['orderId', 'ID']);
      
      // Получаем позиции заказа
      let items = await getOrderDetails(orderId);
      
      // Если не получили через API, проверяем данные в самом заказе
      if (items.length === 0) {
        if (order.orderItems && Array.isArray(order.orderItems)) {
          items = order.orderItems;
        } else if (order.items && Array.isArray(order.items)) {
          items = order.items;
        } else if (order.OrderItems && Array.isArray(order.OrderItems)) {
          items = order.OrderItems;
        }
      }
      
      // Вычисляем общую сумму
      const totalAmount = items.reduce((sum, item) => {
        const price = item.totalPrice || item.TotalPrice || 
                      item.priceAtOrder || item.PriceAtOrder || 
                      item.dishPrice || item.DishPrice || 
                      item.price || item.Price || 0;
        const quantity = item.quantity || item.Quantity || 1;
        
        if (item.totalPrice || item.TotalPrice) {
          return sum + (item.totalPrice || item.TotalPrice);
        }
        return sum + (price * quantity);
      }, 0);
      
      const detailedOrder = {
        ...order,
        items: items,
        totalAmount: totalAmount
      };
      
      setSelectedOrder(detailedOrder);
      setShowDetails(true);
    } catch (err) {
      console.error('Ошибка при открытии деталей:', err);
      alert('Не удалось загрузить детали заказа. Попробуйте позже.');
    }
  };

  const handleCreateNewOrder = () => {
    navigate('/menu');
  };

  const formatDate = (dateValue) => {
    if (!dateValue) return 'Нет данных';
    
    try {
      const date = new Date(dateValue);
      if (isNaN(date.getTime())) {
        return 'Неверная дата';
      }
      
      return date.toLocaleString('ru-RU', {
        hour: '2-digit',
        minute: '2-digit',
        day: '2-digit',
        month: '2-digit',
        year: 'numeric'
      });
    } catch {
      return String(dateValue);
    }
  };

  const formatTime = (dateValue) => {
    if (!dateValue) return '';
    
    try {
      const date = new Date(dateValue);
      if (isNaN(date.getTime())) {
        return '';
      }
      
      return date.toLocaleTimeString('ru-RU', {
        hour: '2-digit',
        minute: '2-digit'
      });
    } catch {
      return '';
    }
  };

  const getStatusText = (status) => {
    const statusMap = {
      'готовится': 'Готовится',
      'готов': 'Готов',
      'выдан': 'Выдан',
      'оплачен': 'Оплачен'
    };
    
    const lowerStatus = String(status || '').toLowerCase();
    return statusMap[lowerStatus] || status || 'Неизвестно';
  };

  // Вкладки
  const tabs = [
    { id: 'все', label: 'Все заказы', emoji: '📋' },
    { id: 'готовится', label: 'Готовятся', emoji: '👨‍🍳' },
    { id: 'готов', label: 'Готовые', emoji: '✅' },
    { id: 'выдан', label: 'Выданные', emoji: '🍽️' },
    { id: 'оплачен', label: 'Оплаченные', emoji: '💰' }
  ];

  // Статистика по статусам
  const statusCounts = {
    все: orders.length,
    готовится: orders.filter(o => {
      const status = getOrderField(o, 'статус', ['status', 'orderStatus']);
      return getStatusText(status) === 'Готовится';
    }).length,
    готов: orders.filter(o => {
      const status = getOrderField(o, 'статус', ['status', 'orderStatus']);
      return getStatusText(status) === 'Готов';
    }).length,
    выдан: orders.filter(o => {
      const status = getOrderField(o, 'статус', ['status', 'orderStatus']);
      return getStatusText(status) === 'Выдан';
    }).length,
    оплачен: orders.filter(o => {
      const status = getOrderField(o, 'статус', ['status', 'orderStatus']);
      return getStatusText(status) === 'Оплачен';
    }).length
  };

  // Определяем, какие кнопки статуса показывать
  const getStatusButtons = (status, orderId) => {
    const statusText = getStatusText(status);
    const buttons = [];
    
    // Кнопки по логике: готовится -> готов -> выдан -> оплачен
    switch(statusText) {
      case 'Готовится':
        buttons.push(
          <button 
            key="ready"
            className="btn btn-ready"
            onClick={() => handleUpdateStatus(orderId, 'готов', false)}
            title="Отметить как готовый"
            disabled={processing}
          >
            <span className="btn-icon">✅</span>
            Готово
          </button>
        );
        break;
        
      case 'Готов':
        buttons.push(
          <button 
            key="issued"
            className="btn btn-issued"
            onClick={() => handleUpdateStatus(orderId, 'выдан', false)}
            title="Отметить как выданный"
            disabled={processing}
          >
            <span className="btn-icon">🚀</span>
            Выдать
          </button>
        );
        break;
        
      case 'Выдан':
        buttons.push(
          <button 
            key="paid"
            className="btn btn-paid"
            onClick={() => handleUpdateStatus(orderId, 'оплачен', false)}
            title="Отметить как оплаченный"
            disabled={processing}
          >
            <span className="btn-icon">💰</span>
            Оплатить
          </button>
        );
        break;
    }
    
    // Кнопка УДАЛЕНИЯ заказа (всегда видна)
    buttons.push(
      <button 
        key="delete"
        className="btn btn-cancel"
        onClick={() => handleCancelOrder(orderId, false)}
        title="Удалить заказ из системы"
        disabled={processing}
      >
        <span className="btn-icon">❌</span>
        Удалить
      </button>
    );
    
    return buttons;
  };

  // Обработчик изменения статуса в модальном окне
  const handleDetailStatusUpdate = async () => {
    if (!selectedOrder || processing) return;
    
    const orderId = getOrderField(selectedOrder, 'id');
    const currentStatus = getStatusText(getOrderField(selectedOrder, 'статус'));
    let newStatus = '';
    
    switch(currentStatus) {
      case 'Готовится':
        newStatus = 'готов';
        break;
      case 'Готов':
        newStatus = 'выдан';
        break;
      case 'Выдан':
        newStatus = 'оплачен';
        break;
      default:
        return;
    }
    
    const success = await handleUpdateStatus(orderId, newStatus, false);
    if (success) {
      // Обновляем статус в модальном окне без его закрытия
      const updatedOrder = { ...selectedOrder };
      const statusField = Object.keys(updatedOrder).find(key => 
        ['статус', 'status', 'orderStatus'].includes(key.toLowerCase())
      );
      if (statusField) {
        updatedOrder[statusField] = newStatus;
      }
      setSelectedOrder(updatedOrder);
    }
  };

  // Обработчик удаления в модальном окне
  const handleDetailDelete = async () => {
    if (!selectedOrder || processing) return;
    
    const orderId = getOrderField(selectedOrder, 'id');
    const success = await handleCancelOrder(orderId, false);
    if (success) {
      // Закрываем модальное окно после успешного удаления
      setShowDetails(false);
    }
  };

  if (loading && orders.length === 0) {
    return (
      <div className="orders-page">
        <Header />
        <div className="loading-container">
          <div className="spinner"></div>
          <p>Загрузка заказов...</p>
        </div>
      </div>
    );
  }

  return (
    <div className="orders-page">
      <Header />
      
      <main className="orders-content">
        <div className="orders-container">
          {/* Заголовок */}
          <div className="orders-header">
            <div className="header-left">
              <h1>Управление заказами</h1>
              <p className="orders-subtitle">Отслеживайте и управляйте заказами из зала</p>
            </div>
            <div className="header-actions">
              <button className="btn btn-orange" onClick={handleCreateNewOrder}>
                <span className="btn-icon">+</span>
                Новый заказ
              </button>
              <button className="btn btn-refresh" onClick={loadData}>
                Обновить
              </button>
            </div>
          </div>

          {/* Вкладки */}
          <div className="orders-tabs">
            {tabs.map(tab => (
              <button
                key={tab.id}
                className={`tab-btn ${activeTab === tab.id ? 'active' : ''}`}
                onClick={() => setActiveTab(tab.id)}
              >
                <span className="tab-emoji">{tab.emoji}</span>
                <span className="tab-label">{tab.label}</span>
                {statusCounts[tab.id] > 0 && (
                  <span className="tab-count">{statusCounts[tab.id]}</span>
                )}
              </button>
            ))}
          </div>

          {error && (
            <div className="error-message">
              <p>{error}</p>
              <button onClick={loadData} className="btn btn-retry">
                Попробовать снова
              </button>
            </div>
          )}

          {/* Список заказов в виде "чеков" */}
          <div className="orders-grid">
            {filteredOrders.length > 0 ? (
              filteredOrders.map(order => {
                const orderId = getOrderField(order, 'id', ['orderId', 'ID']);
                const tableNumber = getOrderField(order, 'номер_стола', ['tableNumber', 'table', 'стол']);
                const employeeIdField = getOrderField(order, 'id_сотрудника', ['employeeId', 'сотрудник', 'employee']);
                const orderDate = getOrderField(order, 'дата_заказа', ['date', 'orderDate', 'дата']);
                const status = getOrderField(order, 'статус', ['status', 'orderStatus']);
                
                return (
                  <div key={orderId} className="order-card">
                    {/* Шапка чека */}
                    <div className="check-header">
                      <div className="check-title">
                        <span className="check-emoji">🧾</span>
                        <div>
                          <h3 className="check-number">Заказ #{orderId}</h3>
                          <p className="check-time">{formatDate(orderDate)}</p>
                        </div>
                      </div>
                      <div className="check-status">
                        <span className={`status-badge status-${getStatusText(status).toLowerCase()}`}>
                          {getStatusText(status)}
                        </span>
                      </div>
                    </div>

                    {/* Информация о заказе */}
                    <div className="check-info">
                      <div className="info-row">
                        <span className="info-label">Стол:</span>
                        <span className="info-value">№{tableNumber}</span>
                      </div>
                      <div className="info-row">
                        <span className="info-label">Сотрудник:</span>
                        <span className="info-value">ID: {employeeIdField}</span>
                      </div>
                      <div className="info-row">
                        <span className="info-label">Время:</span>
                        <span className="info-value">{formatTime(orderDate)}</span>
                      </div>
                    </div>

                    {/* Действия */}
                    <div className="check-actions">
                      <button 
                        className="btn btn-view-details"
                        onClick={() => handleViewDetails(order)}
                        title="Просмотр деталей заказа"
                      >
                        <span className="btn-icon">👁️</span>
                        Детали
                      </button>
                      
                      <div className="status-actions">
                        {getStatusButtons(status, orderId)}
                      </div>
                    </div>
                  </div>
                );
              })
            ) : (
              <div className="no-orders">
                <div className="no-orders-icon">📭</div>
                <h3>Заказов не найдено</h3>
                <p>Создайте первый заказ или выберите другую вкладку</p>
                <button className="btn btn-orange" onClick={handleCreateNewOrder}>
                  Создать заказ
                </button>
              </div>
            )}
          </div>

          {/* Детали заказа */}
          {showDetails && selectedOrder && (
            <div className="order-details-overlay" onClick={() => setShowDetails(false)}>
              <div className="order-details" onClick={(e) => e.stopPropagation()}>
                <button className="close-details" onClick={() => setShowDetails(false)} disabled={processing}>×</button>
                
                <div className="details-header">
                  <div className="details-title">
                    <span className="details-emoji">🧾</span>
                    <div>
                      <h2>Чек #{getOrderField(selectedOrder, 'id')}</h2>
                      <p className="details-subtitle">
                        Стол №{getOrderField(selectedOrder, 'номер_стола', ['tableNumber', 'table', 'стол'])}
                      </p>
                    </div>
                  </div>
                </div>

                <div className="details-info">
                  <div className="info-grid">
                    <div className="info-item">
                      <span className="info-label">Дата заказа:</span>
                      <span className="info-value">
                        {formatDate(getOrderField(selectedOrder, 'дата_заказа', ['date', 'orderDate', 'дата']))}
                      </span>
                    </div>
                    <div className="info-item">
                      <span className="info-label">Сотрудник:</span>
                      <span className="info-value">
                        ID: {getOrderField(selectedOrder, 'id_сотрудника', ['employeeId', 'сотрудник', 'employee'])}
                      </span>
                    </div>
                    <div className="info-item">
                      <span className="info-label">Статус:</span>
                      <span className="info-value">
                        {getStatusText(getOrderField(selectedOrder, 'статус'))}
                      </span>
                    </div>
                  </div>
                </div>

                {/* Состав заказа */}
                {selectedOrder.items && selectedOrder.items.length > 0 ? (
                  <div className="order-items">
                    <h3>Состав заказа</h3>
                    <div className="items-list">
                      <div className="items-header">
                        <div className="header-col">Блюдо</div>
                        <div className="header-col">Кол-во</div>
                        <div className="header-col">Цена</div>
                        <div className="header-col">Сумма</div>
                      </div>
                      
                      {selectedOrder.items.map((item, index) => {
                        const dishName = item.dishName || item.DishName || 
                                         item.name || item.Name || 
                                         item.dish?.name || 'Неизвестное блюдо';
                        const quantity = item.quantity || item.Quantity || 1;
                        const dishPrice = item.dishPrice || item.DishPrice || 
                                          item.price || item.Price || 
                                          item.dish?.price || 0;
                        const totalPrice = item.totalPrice || item.TotalPrice || 
                                          (dishPrice * quantity);
                        
                        return (
                          <div key={index} className="item-row">
                            <div className="item-name">{dishName}</div>
                            <div className="item-quantity">{quantity} шт.</div>
                            <div className="item-price">{dishPrice.toFixed(2)} ₽</div>
                            <div className="item-total">{totalPrice.toFixed(2)} ₽</div>
                          </div>
                        );
                      })}
                      
                      <div className="total-row">
                        <span>Итого:</span>
                        <span className="total-amount">{selectedOrder.totalAmount.toFixed(2)} ₽</span>
                      </div>
                    </div>
                  </div>
                ) : (
                  <div className="details-notice">
                    <p>📭 Состав заказа не найден</p>
                    <p className="small-text">Проверьте подключение к API или наличие данных</p>
                  </div>
                )}
                
                <div className="details-actions">
                  <button 
                    className="btn btn-orange"
                    onClick={handleDetailStatusUpdate}
                    disabled={processing || getStatusText(getOrderField(selectedOrder, 'статус')) === 'Оплачен'}
                  >
                    {(() => {
                      const status = getStatusText(getOrderField(selectedOrder, 'статус'));
                      if (processing) return 'Обработка...';
                      switch(status) {
                        case 'Готовится': return 'Отметить готовым';
                        case 'Готов': return 'Отметить выданным';
                        case 'Выдан': return 'Отметить оплаченным';
                        case 'Оплачен': return 'Заказ оплачен';
                        default: return 'Изменить статус';
                      }
                    })()}
                  </button>
                  
                  <button 
                    className="btn btn-cancel"
                    onClick={handleDetailDelete}
                    disabled={processing}
                  >
                    <span className="btn-icon">❌</span>
                    {processing ? 'Удаление...' : 'Удалить заказ'}
                  </button>
                </div>
                
                {processing && (
                  <div className="processing-overlay">
                    <div className="spinner"></div>
                    <p>Выполняется операция...</p>
                  </div>
                )}
              </div>
            </div>
          )}
        </div>
      </main>
    </div>
  );
}

export default OrdersPage;