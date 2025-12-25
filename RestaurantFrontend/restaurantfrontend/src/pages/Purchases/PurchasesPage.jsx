// src/pages/Purchases/PurchasesPage.jsx
import React, { useState, useEffect, useCallback } from 'react';
import Header from '../../components/layout/Header';
import './PurchasesPage.css';
import { api } from '../../services/api';

function PurchasesPage() {
  const [activeTab, setActiveTab] = useState('ingredients');
  const [ingredients, setIngredients] = useState([]);
  const [purchases, setPurchases] = useState([]);
  const [suppliers, setSuppliers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [employeeId, setEmployeeId] = useState(null);
  
  // Модальное окно закупки
  const [showPurchaseModal, setShowPurchaseModal] = useState(false);
  const [selectedIngredient, setSelectedIngredient] = useState(null);
  const [purchaseQuantity, setPurchaseQuantity] = useState('');
  const [selectedSupplier, setSelectedSupplier] = useState('');
  
  // Фильтры
  const [filterNeedsRestock, setFilterNeedsRestock] = useState(false);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      setError('');
      
      // Загружаем все данные параллельно
      const [ingredientsData, purchasesData, suppliersData] = await Promise.all([
        api.getIngredients().catch(err => {
          console.warn('Не удалось загрузить ингредиенты:', err);
          return [];
        }),
        api.getPurchases().catch(err => {
          console.warn('Не удалось загрузить закупки:', err);
          return [];
        }),
        api.getSuppliers().catch(err => {
          console.warn('Не удалось загрузить поставщиков:', err);
          return [];
        })
      ]);
      
      // Форматируем ингредиенты (добавляем складские данные если их нет)
      const formattedIngredients = ingredientsData.map(ing => ({
        ...ing,
        currentStock: ing.currentStock || ing.quantity || 0,
        minStock: ing.minStock || 10,
        unit: ing.unit || 'кг',
        name: ing.name || ing.title || 'Без названия'
      }));
      
      setIngredients(formattedIngredients);
      setPurchases(purchasesData);
      setSuppliers(suppliersData);
      
    } catch (err) {
      console.error('Ошибка загрузки данных:', err);
      setError('Ошибка загрузки данных. Проверьте подключение к серверу.');
      
      // Очищаем данные при ошибке
      setIngredients([]);
      setPurchases([]);
      setSuppliers([]);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    // ПРОСТОЕ ПОЛУЧЕНИЕ ID
    const id = api.getCurrentEmployeeId();
    setEmployeeId(id);
    console.log('👤 ID сотрудника установлен:', id);

    loadData();
  }, [loadData]);

  // Функция для проверки необходимости пополнения
  const needsRestock = (ingredient) => {
    return (ingredient.currentStock || 0) <= (ingredient.minStock || 10);
  };

  // Фильтрация ингредиентов
  const filteredIngredients = filterNeedsRestock 
    ? ingredients.filter(needsRestock)
    : ingredients;

  // Фильтрация закупок по статусу
  const getPurchasesByStatus = (status) => {
    return purchases.filter(p => {
      const purchaseStatus = p.status || p.Status || '';
      return purchaseStatus.toLowerCase() === status.toLowerCase();
    });
  };

  const orderedPurchases = getPurchasesByStatus('заказано');
  const deliveredPurchases = getPurchasesByStatus('доставлено');

  const handleCreatePurchase = (ingredient = null) => {
    // Проверяем наличие данных
    if (ingredients.length === 0) {
      alert('Нет доступных ингредиентов для заказа');
      return;
    }

    if (suppliers.length === 0) {
      alert('Нет доступных поставщиков. Добавьте поставщиков в систему.');
      return;
    }

    setSelectedIngredient(ingredient || ingredients[0]);
    
    if (ingredient) {
      const needed = Math.max(1, (ingredient.minStock || 10) - (ingredient.currentStock || 0));
      setPurchaseQuantity(needed.toString());
    } else {
      const firstIngredient = ingredients[0];
      const needed = Math.max(1, (firstIngredient.minStock || 10) - (firstIngredient.currentStock || 0));
      setPurchaseQuantity(needed.toString());
    }
    
    if (suppliers.length > 0) {
      setSelectedSupplier(suppliers[0].id.toString());
    }
    
    setShowPurchaseModal(true);
  };

  const handleSubmitPurchase = async () => {
    if (!selectedSupplier || !purchaseQuantity || !selectedIngredient) {
      alert('Заполните все поля');
      return;
    }

    const quantity = parseFloat(purchaseQuantity);
    if (isNaN(quantity) || quantity <= 0) {
      alert('Введите корректное количество');
      return;
    }

    try {
      const purchaseData = {
        supplierId: parseInt(selectedSupplier),
        ingredientId: selectedIngredient.id,
        quantity: quantity
      };

      console.log('Создаем закупку:', purchaseData);
      console.log('ID сотрудника:', employeeId);
      
      // Используем employeeId или дефолтное значение
      const effectiveEmployeeId = employeeId || 1;
      await api.createPurchase(purchaseData, effectiveEmployeeId);
      alert('Заявка на закупку создана!');
      
      setShowPurchaseModal(false);
      setSelectedIngredient(null);
      setPurchaseQuantity('');
      setSelectedSupplier('');
      
      // Обновляем данные
      await loadData();
      
    } catch (err) {
      console.error('Ошибка создания закупки:', err);
      alert(`Ошибка: ${err.message || 'Не удалось создать закупку'}`);
    }
  };

  const handleUpdateStatus = async (purchaseId, newStatus) => {
    if (!window.confirm(`Изменить статус закупки #${purchaseId} на "${getStatusText(newStatus)}"?`)) {
      return;
    }

    try {
      await api.updatePurchaseStatus(purchaseId, newStatus);
      alert(`Статус закупки #${purchaseId} изменен на "${getStatusText(newStatus)}"`);
      
      // Обновляем данные
      await loadData();
      
    } catch (err) {
      console.error('Ошибка обновления статуса:', err);
      alert(`Ошибка: ${err.message || 'Не удалось изменить статус'}`);
    }
  };

  const getStatusText = (status) => {
    const statusMap = {
      'заказано': 'Заказано',
      'доставлено': 'Доставлено',
      'отменено': 'Отменено',
      'ожидает': 'Ожидает'
    };
    
    const lowerStatus = String(status || '').toLowerCase();
    return statusMap[lowerStatus] || status || 'Неизвестно';
  };

  const formatDate = (dateValue) => {
    if (!dateValue) return 'Не указано';
    
    try {
      const date = new Date(dateValue);
      if (isNaN(date.getTime())) {
        return 'Неверная дата';
      }
      
      return date.toLocaleDateString('ru-RU', {
        day: '2-digit',
        month: '2-digit',
        year: 'numeric'
      });
    } catch {
      return String(dateValue);
    }
  };

  const getIngredientName = (ingredientId) => {
    const ingredient = ingredients.find(i => i.id === ingredientId);
    return ingredient ? ingredient.name : `Ингредиент #${ingredientId}`;
  };

  const getSupplierName = (supplierId) => {
    const supplier = suppliers.find(s => s.id === supplierId);
    return supplier ? supplier.name : `Поставщик #${supplierId}`;
  };

  const refreshData = () => {
    loadData();
  };

  // Проверяем возможность создания заявки
  const canCreatePurchase = ingredients.length > 0 && suppliers.length > 0;

  if (loading) {
    return (
      <div className="purchases-page">
        <Header />
        <div className="loading-container">
          <div className="spinner"></div>
          <p>Загрузка данных...</p>
        </div>
      </div>
    );
  }

  return (
    <div className="purchases-page">
      <Header />
      
      <main className="purchases-content">
        <div className="purchases-container">
          {/* Заголовок */}
          <div className="purchases-header">
            <div className="header-left">
              <h1>📦 Управление закупками</h1>
              <p className="purchases-subtitle">Контроль запасов и управление поставками</p>
              {employeeId && (
                <div style={{ marginTop: '10px', fontSize: '14px', color: '#666' }}>
                  👤 ID сотрудника: <strong>{employeeId}</strong>
                </div>
              )}
            </div>
            <div className="header-actions">
              <button 
                className="btn btn-orange" 
                onClick={() => handleCreatePurchase()}
                disabled={!canCreatePurchase}
                title={!canCreatePurchase ? 
                  (ingredients.length === 0 ? 'Нет ингредиентов' : 'Нет поставщиков') : 
                  'Создать новую закупку'}
              >
                <span className="btn-icon">+</span>
                Новая закупка
              </button>
              <button className="btn btn-refresh" onClick={refreshData}>
                Обновить
              </button>
            </div>
          </div>

          {/* Вкладки */}
          <div className="purchases-tabs">
            <button
              className={`tab-btn ${activeTab === 'ingredients' ? 'active' : ''}`}
              onClick={() => setActiveTab('ingredients')}
            >
              <span className="tab-emoji">🥦</span>
              <span className="tab-label">Ингредиенты</span>
              <span className="tab-count">{ingredients.length}</span>
            </button>
            
            <button
              className={`tab-btn ${activeTab === 'orders' ? 'active' : ''}`}
              onClick={() => setActiveTab('orders')}
            >
              <span className="tab-emoji">📋</span>
              <span className="tab-label">Заявки</span>
              {orderedPurchases.length > 0 && (
                <span className="tab-count">{orderedPurchases.length}</span>
              )}
            </button>
            
            <button
              className={`tab-btn ${activeTab === 'deliveries' ? 'active' : ''}`}
              onClick={() => setActiveTab('deliveries')}
            >
              <span className="tab-emoji">🚚</span>
              <span className="tab-label">Доставки</span>
              {deliveredPurchases.length > 0 && (
                <span className="tab-count">{deliveredPurchases.length}</span>
              )}
            </button>
          </div>

          {error && (
            <div className="error-message">
              <p>{error}</p>
              <button onClick={refreshData} className="btn btn-retry">
                Попробовать снова
              </button>
            </div>
          )}

          {/* Контент вкладок */}
          <div className="tab-content">
            {activeTab === 'ingredients' && (
              <div className="ingredients-tab">
                <div className="tab-header">
                  <h2>Складские запасы</h2>
                  <div className="tab-filters">
                    <label className="filter-checkbox">
                      <input
                        type="checkbox"
                        checked={filterNeedsRestock}
                        onChange={(e) => setFilterNeedsRestock(e.target.checked)}
                      />
                      <span>Только для пополнения</span>
                    </label>
                  </div>
                </div>

                <div className="table-container">
                  <table className="ingredients-table">
                    <thead>
                      <tr>
                        <th>Название</th>
                        <th>Ед. изм.</th>
                        <th>Текущий остаток</th>
                        <th>Мин. запас</th>
                        <th>Статус</th>
                        <th>Действия</th>
                      </tr>
                    </thead>
                    <tbody>
                      {filteredIngredients.length > 0 ? (
                        filteredIngredients.map(ingredient => {
                          const needsRestockFlag = needsRestock(ingredient);
                          
                          return (
                            <tr 
                              key={ingredient.id} 
                              className={needsRestockFlag ? 'needs-restock' : ''}
                            >
                              <td className="ingredient-name">
                                {ingredient.name}
                              </td>
                              <td>{ingredient.unit}</td>
                              <td>
                                <div className="stock-info">
                                  <span className="stock-amount">{ingredient.currentStock}</span>
                                  {needsRestockFlag && (
                                    <span className="stock-warning">⚠️</span>
                                  )}
                                </div>
                              </td>
                              <td>{ingredient.minStock}</td>
                              <td>
                                <span className={`status-badge ${needsRestockFlag ? 'status-critical' : 'status-ok'}`}>
                                  {needsRestockFlag ? 'Требуется пополнение' : 'В норме'}
                                </span>
                              </td>
                              <td>
                                <button
                                  className="btn btn-small btn-order"
                                  onClick={() => handleCreatePurchase(ingredient)}
                                  title={suppliers.length === 0 ? 
                                    'Нет доступных поставщиков' : 
                                    'Создать заявку на закупку'}
                                  disabled={suppliers.length === 0}
                                >
                                  {suppliers.length === 0 ? 'Нет поставщиков' : 'Заказать'}
                                </button>
                              </td>
                            </tr>
                          );
                        })
                      ) : (
                        <tr>
                          <td colSpan="6" className="no-data">
                            <div className="no-data-content">
                              <span className="no-data-icon">📭</span>
                              <p>Нет данных для отображения</p>
                            </div>
                          </td>
                        </tr>
                      )}
                    </tbody>
                  </table>
                </div>

                <div className="summary-info">
                  <div className="summary-item">
                    <span className="summary-label">Всего ингредиентов:</span>
                    <span className="summary-value">{ingredients.length}</span>
                  </div>
                  <div className="summary-item">
                    <span className="summary-label">Требуют пополнения:</span>
                    <span className="summary-value critical">
                      {ingredients.filter(needsRestock).length}
                    </span>
                  </div>
                  <div className="summary-item">
                    <span className="summary-label">В норме:</span>
                    <span className="summary-value ok">
                      {ingredients.filter(i => !needsRestock(i)).length}
                    </span>
                  </div>
                  <div className="summary-item">
                    <span className="summary-label">Поставщики:</span>
                    <span className="summary-value">{suppliers.length}</span>
                  </div>
                </div>
              </div>
            )}

            {activeTab === 'orders' && (
              <div className="orders-tab">
                <div className="tab-header">
                  <h2>Активные заявки на закупку</h2>
                  <p className="tab-subtitle">Заявки, ожидающие выполнения</p>
                </div>

                <div className="table-container">
                  <table className="purchases-table">
                    <thead>
                      <tr>
                        <th>ID</th>
                        <th>Ингредиент</th>
                        <th>Поставщик</th>
                        <th>Количество</th>
                        <th>Дата заказа</th>
                        <th>Статус</th>
                        <th>Действия</th>
                      </tr>
                    </thead>
                    <tbody>
                      {orderedPurchases.length > 0 ? (
                        orderedPurchases.map(purchase => (
                          <tr key={purchase.id}>
                            <td className="purchase-id">#{purchase.id}</td>
                            <td>{getIngredientName(purchase.ingredientId)}</td>
                            <td>{getSupplierName(purchase.supplierId)}</td>
                            <td>{purchase.quantity} {ingredients.find(i => i.id === purchase.ingredientId)?.unit || 'ед.'}</td>
                            <td>{formatDate(purchase.orderDate)}</td>
                            <td>
                              <span className="status-badge status-ordered">
                                {getStatusText(purchase.status)}
                              </span>
                            </td>
                            <td>
                              <div className="action-buttons">
                                <button
                                  className="btn btn-small btn-delivered"
                                  onClick={() => handleUpdateStatus(purchase.id, 'доставлено')}
                                  title="Отметить как доставленное"
                                >
                                  Доставлено
                                </button>
                                <button
                                  className="btn btn-small btn-cancel"
                                  onClick={() => handleUpdateStatus(purchase.id, 'отменено')}
                                  title="Отменить заявку"
                                >
                                  Отмена
                                </button>
                              </div>
                            </td>
                          </tr>
                        ))
                      ) : (
                        <tr>
                          <td colSpan="7" className="no-data">
                            <div className="no-data-content">
                              <span className="no-data-icon">📋</span>
                              <p>Нет активных заявок</p>
                              {canCreatePurchase && (
                                <button 
                                  className="btn btn-orange btn-small"
                                  onClick={() => handleCreatePurchase()}
                                >
                                  Создать первую заявку
                                </button>
                              )}
                            </div>
                          </td>
                        </tr>
                      )}
                    </tbody>
                  </table>
                </div>
              </div>
            )}

            {activeTab === 'deliveries' && (
              <div className="deliveries-tab">
                <div className="tab-header">
                  <h2>Выполненные поставки</h2>
                  <p className="tab-subtitle">Доставленные закупки</p>
                </div>

                <div className="table-container">
                  <table className="purchases-table">
                    <thead>
                      <tr>
                        <th>ID</th>
                        <th>Ингредиент</th>
                        <th>Поставщик</th>
                        <th>Количество</th>
                        <th>Дата заказа</th>
                        <th>Дата доставки</th>
                        <th>Статус</th>
                      </tr>
                    </thead>
                    <tbody>
                      {deliveredPurchases.length > 0 ? (
                        deliveredPurchases.map(purchase => (
                          <tr key={purchase.id}>
                            <td className="purchase-id">#{purchase.id}</td>
                            <td>{getIngredientName(purchase.ingredientId)}</td>
                            <td>{getSupplierName(purchase.supplierId)}</td>
                            <td>{purchase.quantity} {ingredients.find(i => i.id === purchase.ingredientId)?.unit || 'ед.'}</td>
                            <td>{formatDate(purchase.orderDate)}</td>
                            <td>{formatDate(purchase.deliveryDate)}</td>
                            <td>
                              <span className="status-badge status-delivered">
                                {getStatusText(purchase.status)}
                              </span>
                            </td>
                          </tr>
                        ))
                      ) : (
                        <tr>
                          <td colSpan="7" className="no-data">
                            <div className="no-data-content">
                              <span className="no-data-icon">🚚</span>
                              <p>Нет выполненных поставок</p>
                            </div>
                          </td>
                        </tr>
                      )}
                    </tbody>
                  </table>
                </div>
              </div>
            )}
          </div>
        </div>
      </main>

      {/* Модальное окно создания закупки */}
      {showPurchaseModal && selectedIngredient && (
        <div className="purchase-modal-overlay" onClick={() => setShowPurchaseModal(false)}>
          <div className="purchase-modal" onClick={(e) => e.stopPropagation()}>
            <button className="close-modal" onClick={() => setShowPurchaseModal(false)}>×</button>
            
            <div className="modal-header">
              <h2>📦 Новая закупка</h2>
              <p>Создание заявки на поставку ингредиентов</p>
              <div style={{ fontSize: '12px', color: '#666', marginTop: '5px' }}>
                Создает сотрудник ID: <strong>{employeeId || 'не определен'}</strong>
              </div>
            </div>

            <div className="modal-form">
              <div className="form-group">
                <label htmlFor="ingredient">Ингредиент:</label>
                <select
                  id="ingredient"
                  value={selectedIngredient.id}
                  onChange={(e) => {
                    const ingredient = ingredients.find(i => i.id === parseInt(e.target.value));
                    if (ingredient) {
                      setSelectedIngredient(ingredient);
                      const needed = Math.max(1, (ingredient.minStock || 10) - (ingredient.currentStock || 0));
                      setPurchaseQuantity(needed.toString());
                    }
                  }}
                >
                  {ingredients.map(ingredient => (
                    <option key={ingredient.id} value={ingredient.id}>
                      {ingredient.name} ({ingredient.currentStock}/{ingredient.minStock} {ingredient.unit})
                    </option>
                  ))}
                </select>
              </div>

              <div className="ingredient-info">
                <div className="info-row">
                  <span>Текущий остаток:</span>
                  <span className={needsRestock(selectedIngredient) ? 'critical' : ''}>
                    {selectedIngredient.currentStock} {selectedIngredient.unit}
                  </span>
                </div>
                <div className="info-row">
                  <span>Минимальный запас:</span>
                  <span>{selectedIngredient.minStock} {selectedIngredient.unit}</span>
                </div>
                <div className="info-row">
                  <span>Рекомендуется докупить:</span>
                  <span className="needed-amount">
                    {Math.max(1, (selectedIngredient.minStock || 10) - (selectedIngredient.currentStock || 0))} {selectedIngredient.unit}
                  </span>
                </div>
              </div>

              <div className="form-group">
                <label htmlFor="supplier">Поставщик:</label>
                <select
                  id="supplier"
                  value={selectedSupplier}
                  onChange={(e) => setSelectedSupplier(e.target.value)}
                >
                  <option value="">Выберите поставщика</option>
                  {suppliers.map(supplier => (
                    <option key={supplier.id} value={supplier.id}>
                      {supplier.name} {supplier.phone && `(${supplier.phone})`}
                    </option>
                  ))}
                </select>
              </div>

              <div className="form-group">
                <label htmlFor="quantity">
                  Количество ({selectedIngredient.unit}):
                </label>
                <input
                  type="number"
                  id="quantity"
                  value={purchaseQuantity}
                  onChange={(e) => setPurchaseQuantity(e.target.value)}
                  placeholder="Введите количество"
                  min="0.1"
                  step="0.1"
                />
                <small className="form-hint">
                  Минимум 0.1, рекомендуется: {Math.max(1, (selectedIngredient.minStock || 10) - (selectedIngredient.currentStock || 0))}
                </small>
              </div>
            </div>

            <div className="modal-actions">
              <button 
                className="btn btn-orange" 
                onClick={handleSubmitPurchase}
                 disabled
              >
                Создать заявку
              </button>
              <button className="btn btn-cancel" onClick={() => setShowPurchaseModal(false)}>
                Отмена
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}

export default PurchasesPage;