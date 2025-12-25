import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import {
    getUserBalance,
    getTransactions,
    addTransaction,
    deleteTransaction,
    getUserProfile
} from '../../services/api';
import './Dashboard.css';

const Dashboard = ({ onLogout }) => {
    const [balance, setBalance] = useState(0);
    const [transactions, setTransactions] = useState([]);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState('');
    const [showForm, setShowForm] = useState(false);
    const [transactionType, setTransactionType] = useState('income');
    const [userProfile, setUserProfile] = useState(null);

    const [newTransaction, setNewTransaction] = useState({
        amount: '',
        description: ''
    });

    const navigate = useNavigate();

    useEffect(() => {
        fetchData();
    }, []);

    const fetchData = async () => {
        try {
            setIsLoading(true);
            const [balanceData, transactionsData, profileData] = await Promise.all([
                getUserBalance(),
                getTransactions(),
                getUserProfile()
            ]);
            setBalance(balanceData);
            setTransactions(transactionsData);
            setUserProfile(profileData);
            setError('');
        } catch (err) {
            setError('Ошибка при загрузке данных');
            console.error(err);
        } finally {
            setIsLoading(false);
        }
    };

    const handleAddTransaction = async (e) => {
        e.preventDefault();
        try {
            const amount = transactionType === 'income'
                ? Math.abs(parseInt(newTransaction.amount))
                : -Math.abs(parseInt(newTransaction.amount));

            await addTransaction({
                amount,
                description: newTransaction.description
            });

            setNewTransaction({ amount: '', description: '' });
            setShowForm(false);
            fetchData();
        } catch (err) {
            setError('Ошибка при добавлении транзакции');
            console.error(err);
        }
    };

    const handleDeleteTransaction = async (id) => {
        if (window.confirm('Вы уверены, что хотите удалить эту транзакцию?')) {
            try {
                await deleteTransaction(id);
                fetchData();
            } catch (err) {
                setError('Ошибка при удалении транзакции');
                console.error(err);
            }
        }
    };

    const handleInputChange = (e) => {
        const { name, value } = e.target;
        setNewTransaction(prev => ({
            ...prev,
            [name]: value
        }));
    };

    const formatDate = (dateString) => {
        const date = new Date(dateString);
        return date.toLocaleDateString('ru-RU') + ' ' + date.toLocaleTimeString('ru-RU', {
            hour: '2-digit',
            minute: '2-digit'
        });
    };

    const formatCurrency = (amount) => {
        return new Intl.NumberFormat('ru-RU', {
            style: 'currency',
            currency: 'RUB',
            minimumFractionDigits: 0
        }).format(amount);
    };

    if (isLoading) {
        return <div className="loading">Загрузка данных...</div>;
    }

    return (
        <div className="dashboard-container">
            <div className="dashboard-header">
                <h1>Учет расходов</h1>
                <div>
                    {userProfile && <span style={{ marginRight: '15px' }}>Привет, {userProfile.username}!</span>}
                    <button onClick={onLogout} className="logout-btn">Выйти</button>
                </div>
            </div>

            {error && <div className="error">{error}</div>}

            <div className="balance-section">
                <h2>Текущий баланс</h2>
                <p className="balance-amount">{formatCurrency(balance)}</p>
            </div>

            <div className="controls">
                <button
                    onClick={() => {
                        setTransactionType('income');
                        setShowForm(true);
                    }}
                    className="control-btn income-btn"
                >
                    Добавить доход
                </button>
                <button
                    onClick={() => {
                        setTransactionType('expense');
                        setShowForm(true);
                    }}
                    className="control-btn expense-btn"
                >
                    Добавить расход
                </button>
            </div>

            {showForm && (
                <form onSubmit={handleAddTransaction} className="transaction-form">
                    <h3>{transactionType === 'income' ? 'Добавить доход' : 'Добавить расход'}</h3>
                    <div className="form-grid">
                        <div className="form-group">
                            <label htmlFor="amount">Сумма:</label>
                            <input
                                type="number"
                                id="amount"
                                name="amount"
                                value={newTransaction.amount}
                                onChange={handleInputChange}
                                placeholder="Введите сумму"
                                required
                                min="1"
                            />
                        </div>
                        <div className="form-group">
                            <label htmlFor="description">Описание:</label>
                            <input
                                type="text"
                                id="description"
                                name="description"
                                value={newTransaction.description}
                                onChange={handleInputChange}
                                placeholder="Например: Зарплата"
                                required
                            />
                        </div>
                    </div>
                    <div className="form-actions">
                        <button type="submit" className="submit-btn">
                            {transactionType === 'income' ? 'Добавить доход' : 'Добавить расход'}
                        </button>
                        <button
                            type="button"
                            onClick={() => setShowForm(false)}
                            className="cancel-btn"
                        >
                            Отмена
                        </button>
                    </div>
                </form>
            )}

            <div className="transactions-header">
                <h3>История транзакций</h3>
                <span>{transactions.length} записей</span>
            </div>

            <div className="transactions-list">
                {transactions.length === 0 ? (
                    <div className="no-transactions">Нет транзакций</div>
                ) : (
                    transactions.map(transaction => (
                        <div key={transaction.id} className="transaction-item">
                            <div className="transaction-info">
                                <div className="transaction-description">{transaction.description}</div>
                                <div className="transaction-date">{formatDate(transaction.createdAt)}</div>
                            </div>
                            <div className={`transaction-amount ${transaction.amount >= 0 ? 'income' : 'expense'}`}>
                                {transaction.amount >= 0 ? '+' : ''}{formatCurrency(transaction.amount)}
                            </div>
                            <button
                                onClick={() => handleDeleteTransaction(transaction.id)}
                                className="delete-btn"
                            >
                                Удалить
                            </button>
                        </div>
                    ))
                )}
            </div>
        </div>
    );
};

export default Dashboard;