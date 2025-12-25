// services/api.js
export const API_BASE_URL = 'http://localhost:5139/api';

async function apiRequest(endpoint, options = {}) {
  const headers = {
    'Content-Type': 'application/json',
    ...options.headers,
  };
  
  console.log(`🌐 API запрос: ${endpoint}`);
  
  try {
    const response = await fetch(`${API_BASE_URL}${endpoint}`, {
      ...options,
      headers,
    });
    
    console.log(`📥 Ответ от сервера: ${response.status} ${response.statusText}`);
    
    if (!response.ok) {
      const errorText = await response.text();
      console.error(`❌ Ошибка API (${response.status}):`, errorText);
      
      try {
        const errorJson = JSON.parse(errorText);
        throw new Error(errorJson.message || errorJson.Message || 'Ошибка запроса');
      } catch {
        throw new Error(errorText || `Ошибка запроса: ${response.status}`);
      }
    }
    
    const data = await response.json();
    console.log(`✅ Успешный ответ от ${endpoint}:`, data);
    return data;
    
  } catch (error) {
    console.error(`❌ Ошибка при запросе к ${endpoint}:`, error);
    throw error;
  }
}

export const api = {
  // Аутентификация
  login: (credentials) => apiRequest('/auth/login', {
    method: 'POST',
    body: JSON.stringify(credentials),
  }),
  
  // Блюда
  getDishes: () => apiRequest('/dishes'),
  getAvailableDishes: () => apiRequest('/dishes/available'),
  getDishById: (id) => apiRequest(`/dishes/${id}`),
  updateDishAvailability: (id, isAvailable) => apiRequest(`/dishes/${id}/availability`, {
    method: 'PATCH',
    body: JSON.stringify(isAvailable),
  }),
  
  // Рецепты
  getRecipes: () => apiRequest('/recipes'),
  getDishRecipes: (dishId) => apiRequest(`/recipes/dish/${dishId}`),
  
  // Заказы (тут могут остаться проверки прав)
  getOrders: () => apiRequest('/orders'),
  getOrderById: (id) => apiRequest(`/orders/${id}`),
  getOrderItems: (orderId) => apiRequest(`/orders/${orderId}/items`),
  getAllOrderItems: () => apiRequest('/orders/items/all'),
  createOrder: (orderData, employeeId) => apiRequest('/orders', {
    method: 'POST',
    body: JSON.stringify(orderData),
    headers: {
      'X-Employee-Id': employeeId.toString()
    }
  }),
  updateOrderStatus: (id, status) => apiRequest(`/orders/${id}/status`, {
    method: 'PATCH',
    body: JSON.stringify({ Status: status }),
  }),
  cancelOrder: (id, employeeId) => apiRequest(`/orders/${id}`, {
    method: 'DELETE',
    headers: {
      'X-Employee-Id': employeeId.toString()
    }
  }),
  
  // Ингредиенты
  getIngredients: () => apiRequest('/ingredients'),
  getIngredientById: (id) => apiRequest(`/ingredients/${id}`),
  
  // Поставщики
  getSuppliers: () => apiRequest('/suppliers'),
  getSupplierById: (id) => apiRequest(`/suppliers/${id}`),
  
  // Закупки (тут могут остаться проверки прав)
  getPurchases: () => apiRequest('/purchase'),
  
  createPurchase: (purchaseData, employeeId) => {
    console.log('🛒 Создание закупки:', purchaseData);
    
    const requestData = {
      supplierId: purchaseData.supplierId,
      ingredientId: purchaseData.ingredientId,
      quantity: purchaseData.quantity
    };
    
    console.log('📤 Отправляем данные:', requestData);
    console.log('👤 Employee ID:', employeeId);
    
    return apiRequest('/purchase', {
      method: 'POST',
      body: JSON.stringify(requestData),
    });
  },
  
  updatePurchaseStatus: (id, status) => apiRequest(`/purchase/${id}/status`, {
    method: 'PATCH',
    body: JSON.stringify({ status: status }),
  }),
  
  // Сотрудники
  getEmployees: () => apiRequest('/employees'),
  getEmployeeByLogin: (login) => apiRequest(`/employees/by-login/${login}`),
  
  // ОТЧЕТЫ - БЕЗ ПРОВЕРКИ ПРАВ
  
  // Общая выручка за период
  getTotalRevenue: (startDate = null, endDate = null) => {
    let url = '/reports/revenue';
    
    if (startDate && endDate) {
      url += `?startDate=${startDate}&endDate=${endDate}`;
    }
    
    console.log(`💰 Запрос выручки: ${url}`);
    return apiRequest(url);
  },
  
  // Все блюда отсортированные по популярности
  getAllDishesSortedByPopularity: async (descending = true, limit = null, showAll = false) => {
    let url = `/reports/dishes/popularity?descending=${descending}`;
    
    if (limit) {
      url += `&limit=${limit}`;
    }
    if (showAll) {
      url += `&showAll=true`;
    }
    
    console.log(`📊 Запрос всех блюд по популярности: ${url}`);
    return apiRequest(url);
  },
  
  // Самые популярные блюда (ТОП-15 по умолчанию)
  getMostPopularDishes: () => {
    console.log('📊 Запрос самых популярных блюд...');
    return apiRequest('/reports/dishes/most-popular');
  },
  
  // Самые непопулярные блюда (ТОП-15 по умолчанию)
  getLeastPopularDishes: () => {
    console.log('📉 Запрос самых непопулярных блюд...');
    return apiRequest('/reports/dishes/least-popular');
  },
  
  // ТОП популярных блюд
  getTopPopularDishes: async (limit = 15) => {
    console.log(`🏆 Запрос ТОП-${limit} популярных блюд...`);
    return apiRequest(`/reports/dishes/most-popular?limit=${limit}`);
  },
  
  // ТОП непопулярных блюд
  getTopUnpopularDishes: async (limit = 15) => {
    console.log(`📉 Запрос ТОП-${limit} непопулярных блюд...`);
    return apiRequest(`/reports/dishes/least-popular?limit=${limit}`);
  },
  
  // Самое популярное блюдо
  getMostPopularDish: async () => {
    console.log('👑 Запрос самого популярного блюда...');
    return apiRequest('/reports/dishes/most-popular/single');
  },
  
  // Самое непопулярное блюдо
  getLeastPopularDish: async () => {
    console.log('🥀 Запрос самого непопулярного блюда...');
    return apiRequest('/reports/dishes/least-popular/single');
  },
  
  // Ингредиенты для пополнения
  getIngredientsToRestock: () => {
    console.log('🥦 Запрос ингредиентов для пополнения...');
    return apiRequest('/reports/ingredients/restock');
  },
  
  // Блюда с 0 продаж
  getDishesWithZeroSales: () => {
    console.log('🥀 Запрос блюд без продаж...');
    return apiRequest('/reports/dishes/zero-sales');
  },
  
  // Отчет по продажам (по дням)
  getSalesReport: (startDate = null, endDate = null) => {
    let url = '/reports/sales';
    
    if (startDate && endDate) {
      url += `?startDate=${startDate}&endDate=${endDate}`;
    }
    
    console.log(`📈 Запрос отчета по продажам: ${url}`);
    return apiRequest(url);
  },
  
  // Продажи по сотрудникам
  getEmployeeSales: () => {
    console.log('👥 Запрос продаж по сотрудникам...');
    return apiRequest('/reports/employees/sales');
  },
  
  // Тест подключения
  testConnection: () => {
    console.log('🔌 Тест подключения к серверу...');
    return apiRequest('/simple/test');
  },
  
  // Функция для получения ID сотрудника (оставляем для других методов)
  getCurrentEmployeeId: () => {
    console.log('🔍 Поиск ID сотрудника...');
    
    const userStr = localStorage.getItem('user');
    if (userStr) {
      try {
        const user = JSON.parse(userStr);
        const employeeId = user.id || user.userId || user.employeeId || user.employee_id;
        
        if (employeeId) {
          const id = parseInt(employeeId);
          if (!isNaN(id)) {
            console.log(`✅ ID найден: ${id}`);
            return id;
          }
        }
      } catch (error) {
        console.error('❌ Ошибка парсинга user:', error);
      }
    }
    
    console.log('⚠️ ID не найден, используем ID=1');
    return 12;
  }
};