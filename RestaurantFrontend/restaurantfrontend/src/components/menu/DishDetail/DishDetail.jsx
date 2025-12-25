// components/menu/DishDetail/DishDetail.jsx
import React, { useState, useEffect } from 'react'
import './DishDetail.css'
import { api } from '../../../services/api'

function DishDetail({ dish, onClose, onAddToCart }) {
  const [recipes, setRecipes] = useState([])
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')
  const [canPrepare, setCanPrepare] = useState(false)

  useEffect(() => {
    let isMounted = true
    
    const loadRecipes = async () => {
      if (!dish || !dish.id) return
      
      setLoading(true)
      setError('')
      
      try {
        const dishRecipes = await api.getDishRecipes(dish.id)
        
        try {
          const canPrepareResponse = await fetch(
            `http://localhost:5210/api/recipes/dish/${dish.id}/can-prepare?portions=1`
          );
          if (canPrepareResponse.ok) {
            const canPrepareData = await canPrepareResponse.json();
            setCanPrepare(canPrepareData.canPrepare);
            
            if (canPrepareData.missingIngredients && Array.isArray(canPrepareData.missingIngredients)) {
              const updatedRecipes = dishRecipes.map(recipe => {
                const ingredientDetail = canPrepareData.missingIngredients.find(
                  ing => ing.ingredientId === recipe.ingredientId
                );
                
                if (ingredientDetail) {
                  return {
                    ...recipe,
                    isSufficient: false,
                    requiredAmount: ingredientDetail.required,
                    availableAmount: ingredientDetail.available
                  };
                }
                
                return {
                  ...recipe,
                  isSufficient: true,
                  requiredAmount: recipe.consumptionPerPortion || recipe.amountPerServing,
                  availableAmount: recipe.currentStock || 0
                };
              });
              
              if (isMounted) {
                setRecipes(updatedRecipes);
                return;
              }
            }
          }
        } catch (err) {
          console.log('Не удалось проверить возможность приготовления:', err);
          const updatedRecipes = dishRecipes.map(recipe => {
            const required = recipe.consumptionPerPortion || recipe.amountPerServing || 0;
            const available = recipe.currentStock || 0;
            
            return {
              ...recipe,
              isSufficient: available >= required,
              requiredAmount: required,
              availableAmount: available
            };
          });
          
          const allSufficient = updatedRecipes.every(recipe => recipe.isSufficient);
          setCanPrepare(allSufficient);
          
          if (isMounted) {
            setRecipes(updatedRecipes);
            return;
          }
        }
        
        if (isMounted) {
          const updatedRecipes = dishRecipes.map(recipe => {
            const required = recipe.consumptionPerPortion || recipe.amountPerServing || 0;
            const available = recipe.currentStock || 0;
            
            return {
              ...recipe,
              isSufficient: available >= required,
              requiredAmount: required,
              availableAmount: available
            };
          });
          
          const allSufficient = updatedRecipes.every(recipe => recipe.isSufficient);
          setCanPrepare(allSufficient);
          setRecipes(updatedRecipes);
        }
        
      } catch (err) {
        console.error('Ошибка загрузки рецептов:', err)
        if (isMounted) {
          setError('Не удалось загрузить состав блюда')
        }
      } finally {
        if (isMounted) {
          setLoading(false)
        }
      }
    }
    
    loadRecipes()
    
    return () => {
      isMounted = false
    }
  }, [dish])

  // Функция для добавления в корзину - ВСЕГДА закрываем окно
  const handleAddToCart = () => {
    console.log('Добавление в корзину...');
    
    // Если блюдо недоступно
    if (dish.isAvailable === false) {
      alert('Блюдо недоступно для заказа');
      onClose(); // Закрываем окно после сообщения
      return;
    }
    
    // Если нельзя приготовить
    if (canPrepare === false) {
      alert('Нельзя добавить в корзину: недостаточно ингредиентов для приготовления');
      onClose(); // Закрываем окно после сообщения
      return;
    }
    
    // Если можно добавить
    onAddToCart();
    onClose(); // Закрываем окно после добавления
  };

  // Проверка достаточности ингредиента
  const isIngredientSufficient = (recipe) => {
    if (recipe.isSufficient !== undefined) {
      return recipe.isSufficient;
    }
    
    const required = recipe.consumptionPerPortion || recipe.amountPerServing || 0;
    const available = recipe.currentStock || 0;
    
    return available >= required;
  };

  return (
    <div className="dish-detail-overlay" onClick={onClose}>
      <div className="dish-detail" onClick={(e) => e.stopPropagation()}>
        <button className="close-btn" onClick={onClose}>×</button>
        
        <div className="detail-header">
          <div className="detail-image">
            <div className="detail-image-placeholder">
              <span className="detail-emoji">🍝</span>
            </div>
          </div>
          
          <div className="detail-info">
            <h2 className="detail-name">{dish.name}</h2>
            <p className="detail-price">{dish.priceFormatted || `${dish.price} ₽`}</p>
            
            <div className="availability-info">
              <span className={`status-dot ${dish.isAvailable !== false ? 'available' : 'unavailable'}`}></span>
              <span className="status-text">
                {dish.isAvailable !== false ? 'В наличии' : 'Нет в наличии'}
              </span>
              
              {recipes.length > 0 && (
                <span className={`preparation-dot ${canPrepare ? 'can-prepare' : 'cannot-prepare'}`}></span>
              )}
              <span className="preparation-text">
                {recipes.length > 0 
                  ? canPrepare ? 'Достаточно ингредиентов' : 'Не хватает ингредиентов'
                  : ''}
              </span>
            </div>
            
            {dish.salesCount !== undefined && (
              <div className="sales-info">
                <span className="sales-count">Продано: {dish.salesCount} порций</span>
              </div>
            )}
          </div>
        </div>
        
        <div className="detail-content">
          <div className="recipes-section">
            <h3>Состав блюда:</h3>
            
            {loading ? (
              <div className="loading-indicator">
                <div className="small-spinner"></div>
                <p>Загрузка состава...</p>
              </div>
            ) : error ? (
              <p className="error-text">{error}</p>
            ) : recipes.length > 0 ? (
              <>
                <ul className="recipes-list">
                  {recipes.map(recipe => {
                    const isSufficient = isIngredientSufficient(recipe);
                    const required = recipe.requiredAmount || recipe.consumptionPerPortion || recipe.amountPerServing || 0;
                    const available = recipe.availableAmount || recipe.currentStock || 0;
                    
                    return (
                      <li key={recipe.id || recipe.ingredientId} className="recipe-item">
                        <div className="recipe-item-content">
                          <span className="recipe-ingredient-name">
                            {recipe.ingredientName || recipe.name}
                            {!isSufficient && <span className="insufficient-badge">⚠️</span>}
                          </span>
                          <span className="recipe-amount">
                            {required} {recipe.unit || ''}
                            <span className={`stock-info ${isSufficient ? 'sufficient' : 'insufficient'}`}>
                              (остаток: {available} {recipe.unit || ''})
                              {!isSufficient && available > 0 && (
                                <span className="shortage-amount">
                                  недостаточно: {required - available} {recipe.unit || ''}
                                </span>
                              )}
                              {!isSufficient && available === 0 && (
                                <span className="shortage-amount">
                                  отсутствует
                                </span>
                              )}
                            </span>
                          </span>
                        </div>
                      </li>
                    );
                  })}
                </ul>
              </>
            ) : (
              <p className="no-recipes">
                Рецепт для этого блюда не указан. 
                <br />
                Обратитесь к администратору для добавления состава.
              </p>
            )}
          </div>
        </div>
        
        <div className="detail-actions">
          <button 
            className={`add-to-cart-btn large ${!canPrepare || loading ? 'disabled' : ''}`}
            onClick={handleAddToCart}
            disabled={dish.isAvailable === false || !canPrepare || loading}
            title={
              loading ? "Загрузка данных..." :
              !canPrepare ? "Недостаточно ингредиентов для приготовления" :
              dish.isAvailable === false ? "Блюдо недоступно" :
              "Добавить в корзину"
            }
          >
            {loading ? 'Загрузка...' : 
             canPrepare ? 'Добавить в корзину' : 
             'Недоступно для заказа'}
          </button>
          
          {!canPrepare && recipes.length > 0 && (
            <div className="warning-section">
              <p className="warning-text">
                ⚠️ Недостаточно ингредиентов для приготовления:
              </p>
              <ul className="missing-ingredients">
                {recipes
                  .filter(recipe => !isIngredientSufficient(recipe))
                  .map(recipe => {
                    const required = recipe.requiredAmount || recipe.consumptionPerPortion || recipe.amountPerServing || 0;
                    const available = recipe.availableAmount || recipe.currentStock || 0;
                    
                    return (
                      <li key={recipe.id || recipe.ingredientId}>
                        <strong>{recipe.ingredientName || recipe.name}</strong>: 
                        требуется {required} {recipe.unit || ''}, 
                        в наличии: {available} {recipe.unit || ''}
                        {available > 0 && ` (не хватает: ${required - available} ${recipe.unit || ''})`}
                      </li>
                    );
                  })
                }
              </ul>
            </div>
          )}
        </div>
      </div>
    </div>
  )
}

export default DishDetail