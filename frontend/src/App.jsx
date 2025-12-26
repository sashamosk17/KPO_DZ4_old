import React, { useEffect, useState } from 'react';

const USER_ID = '123e4567-e89b-12d3-a456-426614174000';
const API_GATEWAY = 'http://localhost:5000';

export default function App() {
    const [orders, setOrders] = useState([]);
    const [balance, setBalance] = useState(null);
    const [amount, setAmount] = useState(150);
    const [description, setDescription] = useState('Тестовый заказ');
    const [topupAmount, setTopupAmount] = useState(500);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState('');

    const fetchData = async () => {
        setError('');
        try {
            const [ordersRes, accountRes] = await Promise.all([
                fetch(`${API_GATEWAY}/api/orders/by-user/${USER_ID}`),
                fetch(`${API_GATEWAY}/api/accounts/${USER_ID}`)
            ]);

            if (!ordersRes.ok) {
                throw new Error(`Ошибка загрузки заказов: ${ordersRes.status}`);
            }
            if (!accountRes.ok) {
                throw new Error(`Ошибка загрузки счета: ${accountRes.status}`);
            }

            const ordersData = await ordersRes.json();
            const accountData = await accountRes.json();

            setOrders(ordersData);
            setBalance(accountData.balance);
        } catch (e) {
            setError(e.message);
        }
    };

    useEffect(() => {
        fetchData();
        const interval = setInterval(fetchData, 5000);
        return () => clearInterval(interval);
    }, []);

    const createOrder = async (e) => {
        e.preventDefault();
        setLoading(true);
        setError('');
        try {
            const res = await fetch(`${API_GATEWAY}/api/orders`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({
                    userId: USER_ID,
                    amount: Number(amount),
                    description
                })
            });

            if (!res.ok) {
                throw new Error(`Не удалось создать заказ: ${res.status}`);
            }

            await fetchData();
        } catch (e) {
            setError(e.message);
        } finally {
            setLoading(false);
        }
    };

    const topup = async (e) => {
        e.preventDefault();
        setLoading(true);
        setError('');
        try {
            const res = await fetch(`${API_GATEWAY}/api/accounts/topup`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({
                    userId: USER_ID,
                    amount: Number(topupAmount)
                })
            });

            if (!res.ok) {
                throw new Error(`Не удалось пополнить: ${res.status}`);
            }

            await fetchData();
        } catch (e) {
            setError(e.message);
        } finally {
            setLoading(false);
        }
    };

    const getStatusText = (status) => {
        switch (status) {
            case 0: return 'Ожидание';
            case 1: return 'В обработке';
            case 2: return 'Завершён';
            default: return `Неизвестно (${status})`;
        }
    };

    return (
        <div style={{ fontFamily: 'sans-serif', maxWidth: 900, margin: '20px auto', padding: '0 20px' }}>
            <h1>KPO_DZ4</h1>

            {error && <div style={{ padding: '10px', background: '#fee', color: '#c00', borderRadius: '4px', marginBottom: '20px' }}>{error}</div>}

            <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '20px', marginBottom: '20px' }}>
                <section style={{ border: '1px solid #ddd', padding: '20px', borderRadius: '8px' }}>
                    <h2>Баланс</h2>
                    <p style={{ fontSize: '24px', fontWeight: 'bold', color: '#2c5' }}>
                        {balance !== null ? `${balance} ₽` : '—'}
                    </p>
                    <form onSubmit={topup} style={{ marginTop: '15px' }}>
                        <input
                            type="number"
                            step="0.01"
                            value={topupAmount}
                            onChange={(e) => setTopupAmount(e.target.value)}
                            style={{ padding: '8px', width: '120px', marginRight: '10px' }}
                        />
                        <button type="submit" disabled={loading} style={{ padding: '8px 16px', cursor: 'pointer' }}>
                            Пополнить
                        </button>
                    </form>
                </section>

                <section style={{ border: '1px solid #ddd', padding: '20px', borderRadius: '8px' }}>
                    <h2>Новый заказ</h2>
                    <form onSubmit={createOrder}>
                        <div style={{ marginBottom: '10px' }}>
                            <label>
                                Сумма:
                                <input
                                    type="number"
                                    step="0.01"
                                    value={amount}
                                    onChange={(e) => setAmount(e.target.value)}
                                    style={{ padding: '8px', width: '100%', marginTop: '5px' }}
                                />
                            </label>
                        </div>
                        <div style={{ marginBottom: '10px' }}>
                            <label>
                                Описание:
                                <input
                                    type="text"
                                    value={description}
                                    onChange={(e) => setDescription(e.target.value)}
                                    style={{ padding: '8px', width: '100%', marginTop: '5px' }}
                                />
                            </label>
                        </div>
                        <button type="submit" disabled={loading} style={{ padding: '8px 16px', cursor: 'pointer', width: '100%' }}>
                            {loading ? 'Создаю...' : 'Создать заказ'}
                        </button>
                    </form>
                </section>
            </div>

            <section style={{ border: '1px solid #ddd', padding: '20px', borderRadius: '8px' }}>
                <h2>Мои заказы</h2>
                <table style={{ width: '100%', borderCollapse: 'collapse' }}>
                    <thead>
                        <tr style={{ background: '#f5f5f5' }}>
                            <th style={{ padding: '10px', textAlign: 'left', borderBottom: '2px solid #ddd' }}>ID</th>
                            <th style={{ padding: '10px', textAlign: 'left', borderBottom: '2px solid #ddd' }}>Сумма</th>
                            <th style={{ padding: '10px', textAlign: 'left', borderBottom: '2px solid #ddd' }}>Описание</th>
                            <th style={{ padding: '10px', textAlign: 'left', borderBottom: '2px solid #ddd' }}>Статус</th>
                        </tr>
                    </thead>
                    <tbody>
                        {orders.map((o) => (
                            <tr key={o.id}>
                                <td style={{ padding: '10px', borderBottom: '1px solid #eee', fontSize: '12px', fontFamily: 'monospace' }}>
                                    {o.id.substring(0, 8)}...
                                </td>
                                <td style={{ padding: '10px', borderBottom: '1px solid #eee' }}>{o.amount} ₽</td>
                                <td style={{ padding: '10px', borderBottom: '1px solid #eee' }}>{o.description}</td>
                                <td style={{ padding: '10px', borderBottom: '1px solid #eee' }}>
                                    <span style={{
                                        padding: '4px 8px',
                                        borderRadius: '4px',
                                        background: o.status === 2 ? '#d4edda' : o.status === 1 ? '#fff3cd' : '#f8d7da',
                                        color: o.status === 2 ? '#155724' : o.status === 1 ? '#856404' : '#721c24'
                                    }}>
                                        {getStatusText(o.status)}
                                    </span>
                                </td>
                            </tr>
                        ))}
                    </tbody>
                </table>
                {orders.length === 0 && <p style={{ textAlign: 'center', color: '#999', marginTop: '20px' }}>Заказов пока нет</p>}
            </section>
        </div>
    );
}
