using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Reflection;
using System.Reflection.PortableExecutable;
using System.Xml.Linq;
using static System.Formats.Asn1.AsnWriter;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BuildingBlocks.Contracts;

public class Front
{
    /*
Initializing a Vite + React + TypeScript + Tailwind CSS frontend for your .NET 8 microservices app.
*/

    // 1. Project Structure
    // We'll assume the following:
    // frontend/
    // ├── public/
    // ├── src/
    // │   ├── components/
    // │   ├── pages/
    // │   ├── services/
    // │   ├── store/
    // │   ├── hooks/
    // │   ├── App.tsx
    // │   └── main.tsx
    // ├── index.html
    // ├── tailwind.config.ts
    // ├── postcss.config.ts
    // ├── tsconfig.json
    // └── vite.config.ts

    // 2. We'll begin with key files:

    // src/main.tsx
    //    import React from 'react';
    //import ReactDOM from 'react-dom/client';
    //import App from './App';
    //import './index.css';
    //import { BrowserRouter
    //}
    //from 'react-router-dom';

    //ReactDOM.createRoot(document.getElementById('root')!).render(
    //  <React.StrictMode>
    //    <BrowserRouter>
    //      <App />
    //    </BrowserRouter>
    //  </React.StrictMode>
    //);

    //// src/App.tsx
    //import React from 'react';
    //import { Routes, Route } from 'react-router-dom';
    //import Home from './pages/Home';
    //import Login from './pages/Login';
    //import Register from './pages/Register';
    //import ProductDetails from './pages/ProductDetails';
    //import Cart from './pages/Cart';
    //import Checkout from './pages/Checkout';
    //import Profile from './pages/Profile';

    //function App()
    //{
    //    return (

    //      < Routes >

    //        < Route path = "/" element ={< Home />} />

    //        < Route path = "/login" element ={< Login />} />

    //        < Route path = "/register" element ={< Register />} />

    //        < Route path = "/product/:id" element ={< ProductDetails />} />

    //        < Route path = "/cart" element ={< Cart />} />

    //        < Route path = "/checkout" element ={< Checkout />} />

    //        < Route path = "/profile" element ={< Profile />} />

    //      </ Routes >
    //  );
    //}

    //export default App;

    //// src/index.css
    //@tailwind base;
    //@tailwind components;
    //@tailwind utilities;

    //// tailwind.config.ts
    //import type { Config }
    //from 'tailwindcss';

    //const config: Config = {
    //content: [
    //  "./index.html",
    //    "./src/**/*.{js,ts,jsx,tsx}",
    //  ],
    //  theme:
    //    {
    //    extend: { },
    //  },
    //  plugins: [],
    //}
    //;
    //export default config;

    //// postcss.config.ts
    //export default {
    //  plugins: {
    //tailwindcss: { },
    //    autoprefixer: { },
    //  },
    //};

    //// tsconfig.json
    //{
    //    "compilerOptions": {
    //        "target": "ESNext",
    //    "useDefineForClassFields": true,
    //    "lib": ["DOM", "DOM.Iterable", "ESNext"],
    //    "allowJs": false,
    //    "skipLibCheck": true,
    //    "esModuleInterop": false,
    //    "allowSyntheticDefaultImports": true,
    //    "strict": true,
    //    "forceConsistentCasingInFileNames": true,
    //    "noFallthroughCasesInSwitch": true,
    //    "module": "ESNext",
    //    "moduleResolution": "Bundler",
    //    "resolveJsonModule": true,
    //    "isolatedModules": true,
    //    "noEmit": true,
    //    "jsx": "react-jsx"
    //    },
    //  "include": ["src"],
    //  "references": [{ "path": "./tsconfig.node.json" }]
    //}

    //// vite.config.ts
    //import { defineConfig } from 'vite';
    //import react from '@vitejs/plugin-react';

    //export default defineConfig({
    //  plugins: [react()],
    //  server:
    //{
    //port: 3000,
    //    proxy:
    //    {
    //        '/api': 'http://localhost:5000', // YARP Gateway
    //      '/notifications': {
    //        target: 'http://localhost:5107', // NotificationService
    //        ws: true,
    //      },
    //    },
    //  },
    //});








    //    /*
    //Continuing frontend setup: Redux Toolkit + Zustand state management
    //*/

    //    // src/store/index.ts
    //    import { configureStore
    //}
    //from '@reduxjs/toolkit';
    //import authReducer from './slices/authSlice';

    //export const store = configureStore({
    //  reducer: {
    //    auth: authReducer,
    //  },
    //});

    //export type RootState = ReturnType<typeof store.getState>;
    //export type AppDispatch = typeof store.dispatch;

    //// src/store/slices/authSlice.ts
    //import { createSlice, PayloadAction } from '@reduxjs/toolkit';

    //interface AuthState
    //{
    //    token: string | null;
    //  user: { id: string; email: string
    //} | null;
    //}

    //const initialState: AuthState = {
    //token: null,
    //  user: null,
    //}
    //;

    //const authSlice = createSlice({
    //  name: 'auth',
    //  initialState,
    //  reducers: {
    //    setCredentials(state, action: PayloadAction<AuthState>) {
    //      state.token = action.payload.token;
    //state.user = action.payload.user;
    //    },
    //    logout(state) {
    //    state.token = null;
    //    state.user = null;
    //},
    //  },
    //});

    //export const { setCredentials, logout } = authSlice.actions;
    //export default authSlice.reducer;

    //// src/hooks/useCart.ts (Zustand local state)
    //import { create } from 'zustand';

    //interface CartItem
    //{
    //    productId: string;
    //  name: string;
    //  quantity: number;
    //  price: number;
    //}

    //interface CartState
    //{
    //    items: CartItem[];
    //  addItem: (item: CartItem) => void;
    //  removeItem: (productId: string) => void;
    //  clearCart: () => void;
    //}

    //export const useCart = create<CartState>((set) => ({
    //  items: [],
    //  addItem: (item) => set((state) => {
    //  const existing = state.items.find((i) => i.productId === item.productId);
    //  if (existing)
    //  {
    //      return {
    //      items: state.items.map((i) =>
    //        i.productId === item.productId
    //          ? { ...i, quantity: i.quantity + item.quantity }
    //            : i
    //        ),
    //      };
    //    }
    //    return { items: [...state.items, item] }
    //;
    //  }),
    //  removeItem: (productId) => set((state) => ({
    //items: state.items.filter((i) => i.productId !== productId),
    //  })),
    //  clearCart: () => set({ items: [] }),
    //}));








    //    /*
    //    Frontend API services and Axios instance setup for .NET microservices app
    //    */

    //    // src/services/axios.ts
    //    import axios from 'axios';

    //const instance = axios.create({
    //  baseURL: '/api',
    //  withCredentials: true,
    //});

    //instance.interceptors.request.use((config) => {
    //  const token = localStorage.getItem('token');
    //  if (token) {
    //    config.headers.Authorization = `Bearer ${token}`;
    //  }
    //  return config;
    //});

    //export default instance;

    //// src/services/api/auth.ts
    //import axios from '../axios';

    //export const login = async (email: string, password: string) => {
    //  const response = await axios.post('/auth/login', { email, password });
    //return response.data;
    //};

    //export const register = async (email: string, password: string) => {
    //  const response = await axios.post('/auth/register', { email, password });
    //return response.data;
    //};

    //// src/services/api/catalog.ts
    //import axios from '../axios';

    //export const getProducts = async () => {
    //  const response = await axios.get('/catalog/products');
    //return response.data;
    //};

    //export const getProductById = async (id: string) => {
    //  const response = await axios.get(`/catalog/products/${id}`);
    //return response.data;
    //};

    //// src/services/api/basket.ts
    //import axios from '../axios';

    //export const getBasket = async (userId: string) => {
    //  const response = await axios.get(`/basket/${userId}`);
    //return response.data;
    //};

    //export const updateBasket = async (userId: string, items: any[]) => {
    //  const response = await axios.put(`/basket/${userId}`, { items });
    //return response.data;
    //};

    //export const clearBasket = async (userId: string) => {
    //  const response = await axios.delete(`/basket/${userId}`);
    //return response.data;
    //};

    //// src/services/api/order.ts
    //import axios from '../axios';

    //export const createOrder = async (orderData: any) => {
    //  const response = await axios.post('/order', orderData);
    //return response.data;
    //};

    //// src/services/notification.ts
    //import { HubConnectionBuilder, HubConnection } from '@microsoft/signalr';

    //let connection: HubConnection | null = null;

    //export const startNotificationConnection = async () => {
    //  connection = new HubConnectionBuilder()
    //    .withUrl('/notifications')
    //    .withAutomaticReconnect()
    //    .build();

    //await connection.start();
    //console.log('SignalR connected');

    //connection.on('OrderCreated', (data) => {
    //    console.log('Order Created:', data);
    //});

    //connection.on('PaymentSucceeded', (data) => {
    //    console.log('Payment Succeeded:', data);
    //});
    //};










    //    /*
    //React UI components and pages for .NET microservices e-commerce frontend
    //*/

    //    // src/components/Header.tsx
    //    import { Link
    //}
    //from 'react-router-dom';
    //import { useSelector } from 'react-redux';
    //import { RootState } from '../store';
    //import { useCart } from '../hooks/useCart';

    //const Header = () => {
    //const auth = useSelector((state: RootState) => state.auth);
    //const cart = useCart();

    //return (

    //  < header className = "bg-gray-900 text-white p-4 flex justify-between" >

    //    < Link to = "/" className = "text-xl font-bold" > Shop </ Link >

    //    < nav className = "flex gap-4" >
    //        {
    //    auth.user ? (
    //          <>
    //            < Link to = "/profile" > Profile </ Link >
    //            < Link to = "/cart" > Cart({ cart.items.length})</ Link >
    //          </>
    //        ) : (
    //          <>
    //            < Link to = "/login" > Login </ Link >
    //            < Link to = "/register" > Register </ Link >
    //          </>
    //        )}
    //      </ nav >
    //    </ header >
    //  );
    //};

    //export default Header;

    //// src/components/ProductCard.tsx
    //import { Link } from 'react-router-dom';

    //interface Props
    //{
    //    product: {
    //    id: string;
    //    name: string;
    //    price: number;
    //    imageUrl?: string;
    //  };
    //}

    //const ProductCard = ({ product }: Props) => {
    //  return (
    //    <div className="border rounded-lg p-4 shadow">
    //      <img src={product.imageUrl || '/placeholder.png'} alt ={ product.name}
    //className = "w-full h-48 object-cover" />
    //      < h2 className = "text-lg font-semibold mt-2" >{ product.name}</ h2 >
    //      < p className = "text-green-600 font-bold" >${ product.price}</ p >
    //      < Link to ={`/ product /${ product.id}`}
    //className = "text-blue-600 underline" > View </ Link >
    //    </ div >
    //  );
    //};

    //export default ProductCard;

    //// src/components/CartItem.tsx
    //interface Props
    //{
    //    item: {
    //    productId: string;
    //    name: string;
    //    quantity: number;
    //    price: number;
    //  };
    //onRemove: (id: string) => void;
    //}

    //const CartItem = ({ item, onRemove }: Props) => {
    //  return (
    //    <div className="flex justify-between items-center border-b py-2">
    //      <div>
    //        <h3 className="font-semibold">{item.name}</ h3 >
    //        < p > Qty: { item.quantity}</ p >
    //      </ div >
    //      < div >
    //        < p className = "text-green-600" >${ item.price}</ p >
    //        < button
    //          onClick ={ () => onRemove(item.productId)}
    //className = "text-red-600 text-sm"
    //> Remove </ button >

    //</ div >

    //</ div >
    //  );
    //};

    //export default CartItem;

    //// src/pages/Home.tsx
    //import { useEffect, useState } from 'react';
    //import { getProducts } from '../services/api/catalog';
    //import ProductCard from '../components/ProductCard';

    //const Home = () => {
    //    const [products, setProducts] = useState<any[]>([]);

    //    useEffect(() => {
    //        getProducts().then(setProducts);
    //    }, []);

    //    return (

    //      < div className = "p-4 grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-4" >
    //      {
    //        products.map(product => (
    //        < ProductCard key ={ product.id}
    //        product ={ product} />
    //      ))}
    //    </ div >
    //  );
    //};

    //export default Home;

    //// src/pages/ProductDetails.tsx
    //import { useParams } from 'react-router-dom';
    //import { useEffect, useState } from 'react';
    //import { getProductById } from '../services/api/catalog';
    //import { useCart } from '../hooks/useCart';

    //const ProductDetails = () => {
    //    const { id } = useParams();
    //    const [product, setProduct] = useState<any>(null);
    //    const cart = useCart();

    //    useEffect(() => {
    //        if (id) getProductById(id).then(setProduct);
    //    }, [id]);

    //    if (!product) return < p className = "p-4" > Loading...</ p >;

    //    return (

    //      < div className = "p-4" >

    //        < h1 className = "text-xl font-bold" >{ product.name}</ h1 >

    //        < p className = "text-green-600" >${ product.price}</ p >

    //        < button
    //        className = "mt-4 bg-blue-600 text-white px-4 py-2 rounded"
    //        onClick ={
    //        () =>
    //          cart.addItem({
    //        productId: product.id,
    //            name: product.name,
    //            quantity: 1,
    //            price: product.price,
    //          })
    //        }
    //      > Add to Cart</ button >
    //    </ div >
    //  );
    //};

    //export default ProductDetails;

    //// src/pages/Cart.tsx
    //import { useCart } from '../hooks/useCart';
    //import CartItem from '../components/CartItem';

    //const Cart = () => {
    //    const cart = useCart();

    //    return (

    //      < div className = "p-4" >

    //        < h1 className = "text-xl font-bold mb-4" > Your Cart </ h1 >
    //      { cart.items.length === 0 && < p > Your cart is empty.</ p >}
    //    {
    //        cart.items.map((item) => (

    //      < CartItem key ={ item.productId}
    //        item ={ item}
    //        onRemove ={ cart.removeItem} />
    //      ))}
    //    </ div >
    //  );
    //};

    //export default Cart;







    //    /*
    //Remaining pages: Login, Register, Profile, Checkout
    //*/

    //    // src/pages/Login.tsx
    //    import { useState
    //}
    //from 'react';
    //import { login } from '../services/api/auth';
    //import { useDispatch } from 'react-redux';
    //import { setCredentials } from '../store/slices/authSlice';
    //import { useNavigate } from 'react-router-dom';

    //const Login = () => {
    //    const [email, setEmail] = useState('');
    //    const [password, setPassword] = useState('');
    //    const dispatch = useDispatch();
    //    const navigate = useNavigate();

    //    const handleSubmit = async(e: React.FormEvent) => {
    //        e.preventDefault();
    //        const result = await login(email, password);
    //        dispatch(setCredentials(result));
    //        localStorage.setItem('token', result.token);
    //        navigate('/');
    //    }
    //    ;

    //    return (

    //      < form onSubmit ={ handleSubmit}
    //    className = "p-4 max-w-md mx-auto space-y-4" >

    //        < h1 className = "text-xl font-bold" > Login </ h1 >

    //        < input
    //        className = "w-full border p-2"
    //        placeholder = "Email"
    //        value ={ email}
    //    onChange ={ (e) => setEmail(e.target.value)}
    //      />
    //      < input
    //        type = "password"
    //        className = "w-full border p-2"
    //        placeholder = "Password"
    //        value ={ password}
    //    onChange ={ (e) => setPassword(e.target.value)}
    //      />
    //      < button type = "submit" className = "bg-blue-600 text-white px-4 py-2 rounded" >
    //        Login
    //      </ button >
    //    </ form >
    //  );
    //};

    //export default Login;

    //// src/pages/Register.tsx
    //import { useState } from 'react';
    //import { register } from '../services/api/auth';
    //import { useDispatch } from 'react-redux';
    //import { setCredentials } from '../store/slices/authSlice';
    //import { useNavigate } from 'react-router-dom';

    //const Register = () => {
    //    const [email, setEmail] = useState('');
    //    const [password, setPassword] = useState('');
    //    const dispatch = useDispatch();
    //    const navigate = useNavigate();

    //    const handleSubmit = async(e: React.FormEvent) => {
    //        e.preventDefault();
    //        const result = await register(email, password);
    //        dispatch(setCredentials(result));
    //        localStorage.setItem('token', result.token);
    //        navigate('/');
    //    }
    //    ;

    //    return (

    //      < form onSubmit ={ handleSubmit}
    //    className = "p-4 max-w-md mx-auto space-y-4" >

    //        < h1 className = "text-xl font-bold" > Register </ h1 >

    //        < input
    //        className = "w-full border p-2"
    //        placeholder = "Email"
    //        value ={ email}
    //    onChange ={ (e) => setEmail(e.target.value)}
    //      />
    //      < input
    //        type = "password"
    //        className = "w-full border p-2"
    //        placeholder = "Password"
    //        value ={ password}
    //    onChange ={ (e) => setPassword(e.target.value)}
    //      />
    //      < button type = "submit" className = "bg-green-600 text-white px-4 py-2 rounded" >
    //        Register
    //      </ button >
    //    </ form >
    //  );
    //};

    //export default Register;

    //// src/pages/Profile.tsx
    //import { useSelector, useDispatch } from 'react-redux';
    //import { RootState } from '../store';
    //import { logout } from '../store/slices/authSlice';
    //import { useNavigate } from 'react-router-dom';

    //const Profile = () => {
    //const auth = useSelector((state: RootState) => state.auth);
    //const dispatch = useDispatch();
    //const navigate = useNavigate();

    //const handleLogout = () => {
    //    dispatch(logout());
    //    localStorage.removeItem('token');
    //    navigate('/');
    //};

    //return (

    //  < div className = "p-4" >

    //    < h1 className = "text-xl font-bold" > Profile </ h1 >
    //      { auth.user && < p > Email: { auth.user.email}</ p >}
    //      < button onClick ={ handleLogout}
    //className = "mt-4 text-red-600" >
    //        Logout
    //      </ button >
    //    </ div >
    //  );
    //};

    //export default Profile;

    //// src/pages/Checkout.tsx
    //import { useCart } from '../hooks/useCart';
    //import { createOrder } from '../services/api/order';
    //import { useNavigate } from 'react-router-dom';

    //const Checkout = () => {
    //    const cart = useCart();
    //    const navigate = useNavigate();

    //    const handleCheckout = async () => {
    //    const order = {
    //      userId: 'user-id', // replace with auth userId
    //      items: cart.items,
    //      total: cart.items.reduce((sum, i) => sum + i.price * i.quantity, 0),
    //    };
    //await createOrder(order);
    //cart.clearCart();
    //navigate('/');
    //  };

    //return (

    //  < div className = "p-4" >

    //    < h1 className = "text-xl font-bold" > Checkout </ h1 >

    //    < p > Total: ${ cart.items.reduce((sum, i) => sum + i.price * i.quantity, 0)}</ p >

    //    < button
    //        onClick ={ handleCheckout}
    //className = "mt-4 bg-green-600 text-white px-4 py-2 rounded"
    //>
    //Submit Order
    //</ button >

    //</ div >
    //  );
    //};

    //export default Checkout;








    //    /*
    //Final frontend upgrades: route protection, notification UI, toast feedback
    //*/

    //    // src/pages/Checkout.tsx (updated with toast)
    //    import { useCart
    //}
    //from '../hooks/useCart';
    //import { createOrder } from '../services/api/order';
    //import { useNavigate } from 'react-router-dom';
    //import toast from 'react-hot-toast';

    //const Checkout = () => {
    //const cart = useCart();
    //const navigate = useNavigate();

    //const handleCheckout = async () => {
    //try
    //{
    //    const order = {
    //        userId: 'user-id', // replace with auth userId
    //        items: cart.items,
    //        total: cart.items.reduce((sum, i) => sum + i.price * i.quantity, 0),
    //      };
    //await createOrder(order);
    //cart.clearCart();
    //toast.success('Order placed successfully!');
    //navigate('/');
    //    } catch (error) {
    //    toast.error('Failed to place order.');
    //}
    //  };

    //return (

    //  < div className = "p-4" >

    //    < h1 className = "text-xl font-bold" > Checkout </ h1 >

    //    < p > Total: ${ cart.items.reduce((sum, i) => sum + i.price * i.quantity, 0)}</ p >

    //    < button
    //        onClick ={ handleCheckout}
    //className = "mt-4 bg-green-600 text-white px-4 py-2 rounded"
    //>
    //Submit Order
    //</ button >

    //</ div >
    //  );
    //};

    //export default Checkout;

    //// src/pages/Home.tsx (add toast on error)
    //import { useEffect, useState } from 'react';
    //import { getProducts } from '../services/api/catalog';
    //import ProductCard from '../components/ProductCard';
    //import toast from 'react-hot-toast';

    //const Home = () => {
    //    const [products, setProducts] = useState<any[]>([]);

    //    useEffect(() => {
    //        getProducts()
    //          .then(setProducts)
    //          .catch(() => toast.error('Failed to load products'));
    //    }, []);

    //    return (

    //      < div className = "p-4 grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-4" >
    //      {
    //        products.map(product => (
    //        < ProductCard key ={ product.id}
    //        product ={ product} />
    //      ))}
    //    </ div >
    //  );
    //};

    //export default Home;

    //// src/App.tsx (add route protection & toast)
    //import React from 'react';
    //import { Routes, Route, Navigate } from 'react-router-dom';
    //import Home from './pages/Home';
    //import Login from './pages/Login';
    //import Register from './pages/Register';
    //import ProductDetails from './pages/ProductDetails';
    //import Cart from './pages/Cart';
    //import Checkout from './pages/Checkout';
    //import Profile from './pages/Profile';
    //import Header from './components/Header';
    //import { useSelector } from 'react-redux';
    //import { RootState } from './store';
    //import { Toaster } from 'react-hot-toast';

    //function App()
    //{
    //    const auth = useSelector((state: RootState) => state.auth);

    //    return (

    //      <>

    //        < Header />

    //        < Routes >

    //          < Route path = "/" element ={< Home />} />

    //          < Route path = "/login" element ={< Login />} />

    //          < Route path = "/register" element ={< Register />} />

    //          < Route path = "/product/:id" element ={< ProductDetails />} />

    //          < Route path = "/cart" element ={< Cart />} />

    //          < Route
    //          path = "/checkout"
    //          element ={ auth.user ? < Checkout /> : < Navigate to = "/login" replace />} />
    //        < Route
    //          path = "/profile"
    //          element ={ auth.user ? < Profile /> : < Navigate to = "/login" replace />} />
    //      </ Routes >
    //      < Toaster />
    //    </>
    //  );
    //}

    //export default App;

    //// src/components/NotificationBanner.tsx
    //import { useEffect, useState } from 'react';
    //import { startNotificationConnection } from '../services/notification';

    //const NotificationBanner = () => {
    //const [message, setMessage] = useState('');

    //useEffect(() => {
    //    startNotificationConnection((type, payload) => {
    //    setMessage(`${ type}: ${ JSON.stringify(payload)}`);
    //setTimeout(() => setMessage(''), 6000);
    //    });
    //  }, []);

    //if (!message) return null;

    //return (

    //  < div className = "fixed bottom-4 right-4 bg-yellow-100 text-black px-4 py-2 shadow rounded" >
    //      🔔 { message}
    //    </ div >
    //  );
    //};

    //export default NotificationBanner;

    //// src/services/notification.ts (updated)
    //import { HubConnectionBuilder } from '@microsoft/signalr';

    //let connection: any = null;

    //export const startNotificationConnection = (onNotify: (type: string, data: any) => void) => {
    //  if (connection) return;

    //connection = new HubConnectionBuilder()
    //  .withUrl('/notifications')
    //  .withAutomaticReconnect()
    //  .build();

    //connection.start().then(() => {
    //    console.log('SignalR connected');
    //});

    //connection.on('OrderCreated', (data) => onNotify('OrderCreated', data));
    //connection.on('PaymentSucceeded', (data) => onNotify('PaymentSucceeded', data));
    //};








//    /*
//Dockerfile, Nginx config, and final deployment integration for React + .NET microservice frontend
//*/

//    // Dockerfile
//# Dockerfile
//    FROM node:20-alpine AS build
//WORKDIR /app
//COPY. .
//RUN npm install && npm run build

//FROM nginx:stable-alpine
//COPY --from= build / app / dist / usr / share / nginx / html
//COPY nginx.conf /etc/nginx/nginx.conf
//EXPOSE 80
//CMD["nginx", "-g", "daemon off;"]


//// nginx.conf
//# nginx.conf
//worker_processes 1;
//    events { worker_connections 1024; }

//http {
//  include mime.types;
//default_type application/octet-stream;
//  sendfile on;
//keepalive_timeout  65;

//  server {
//    listen 80;
//    server_name localhost;

//location / {
//      root   /usr/share/nginx/html;
//      index index.html index.htm;
//try_files $uri $uri/ /index.html;
//    }

//    location / api / {
//    proxy_pass http://yarp-gateway:8080/;
//      proxy_set_header Host $host;
//    proxy_set_header X-Real - IP $remote_addr;
//    proxy_set_header X-Forwarded - For $proxy_add_x_forwarded_for;
//    proxy_set_header X-Forwarded - Proto $scheme;
//}

//location / notifications {
//    proxy_pass http://notificationservice:5000/notifications;
//      proxy_http_version 1.1;
//    proxy_set_header Upgrade $http_upgrade;
//    proxy_set_header Connection "Upgrade";
//    proxy_set_header Host $host;
//}
//  }
//}


//// docker-compose.override.yml (or merged into main docker-compose.yml)
//  frontend:
//build:
//context: ./ frontend
//      dockerfile: Dockerfile
//    ports:
//      -"3000:80"
//    depends_on:
//-yarp - gateway
//- notificationservice
//    networks:
//-ecommerce - network

}
