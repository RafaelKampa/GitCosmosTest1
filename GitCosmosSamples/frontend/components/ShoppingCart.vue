<script setup lang="ts">
import { computed, ref } from 'vue';

interface CartItem {
  id: number;
  name: string;
  price: number;
  quantity: number;
}

const items = ref<CartItem[]>([
  { id: 1, name: 'Cosmic keyboard', price: 149.90, quantity: 1 },
  { id: 2, name: 'Orbital mouse', price: 89.90, quantity: 2 },
  { id: 3, name: 'Galaxy desk mat', price: 39.90, quantity: 1 },
]);

const coupon = ref('');
const subtotal = computed(() => items.value.reduce(
  (total, item) => total + item.price * item.quantity, 0,
));

const discount = computed(() =>
  coupon.value.trim().toUpperCase() === 'COSMOS10' ? subtotal.value * 0.10 : 0,
);

const total = computed(() => subtotal.value - discount.value);
const currency = new Intl.NumberFormat('pt-BR', {
  style: 'currency',
  currency: 'BRL',
});

function changeQuantity(id: number, amount: number) {
  const item = items.value.find(candidate => candidate.id === id);
  if (item) item.quantity = Math.max(1, item.quantity + amount);
}

function removeItem(id: number) {
  items.value = items.value.filter(item => item.id !== id);
}
</script>

<template>
  <section aria-label="Shopping cart">
    <h1>Cosmic shopping cart</h1>
    <ul>
      <li v-for="item in items" :key="item.id">
        <span>{{ item.name }} — {{ currency.format(item.price) }}</span>
        <button @click="changeQuantity(item.id, -1)">Decrease quantity</button>
        <span>{{ item.quantity }}</span>
        <button @click="changeQuantity(item.id, 1)">Increase quantity</button>
        <button @click="removeItem(item.id)">Remove item</button>
      </li>
    </ul>

    <label>Coupon <input v-model="coupon" placeholder="COSMOS10" /></label>
    <p>Subtotal: {{ currency.format(subtotal) }}</p>
    <p>Discount: {{ currency.format(discount) }}</p>
    <strong>Total: {{ currency.format(total) }}</strong>
  </section>
</template>
