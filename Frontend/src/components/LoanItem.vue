<template>
  <li :class="['loan', loan.status === 0 ? 'published' : 'unpublished']">
    <div><strong>Номер:</strong> {{ loan.number }}</div>
    <div><strong>Сумма:</strong> {{ loan.amount }}</div>
    <div><strong>Срок:</strong> {{ loan.termValue }} дней</div>
    <div><strong>Ставка:</strong> {{ loan.interestValue }}%</div>
    <div><strong>Статус:</strong> {{ loan.status === 0 ? 'Опубликована' : 'Снята' }}</div>
    <div><strong>Создана:</strong> {{ formatDate(loan.createdAt) }}</div>
    <button @click="changeStatus">
      {{ loan.status === 0 ? 'Снять с публикации' : 'Опубликовать' }}
    </button>
  </li>
</template>

<script setup>
import { defineProps, defineEmits } from 'vue'
import { changeLoanStatus } from '../api/loans'

const props = defineProps({ loan: Object })
const emit = defineEmits(['statusChanged'])

const formatDate = (dateStr) => new Date(dateStr).toLocaleString()

const changeStatus = async () => {
  await changeLoanStatus(props.loan.number)
  emit('statusChanged')
}
</script>
<style scoped>
.loan {
  flex: 1 1 calc(33.333% - 16px);
  max-width: calc(33.333% - 16px);
  background: white;
  border-radius: 12px;
  padding: 20px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
  transition: all 0.3s;
  display: flex;
  flex-direction: column;
  gap: 10px;
  border-left: 4px solid;
}

.loan:hover {
  transform: translateY(-4px);
  box-shadow: 0 8px 20px rgba(0, 0, 0, 0.15);
}

.loan.published {
  border-left-color: #42b983;
}

.loan.unpublished {
  border-left-color: #eda78b;
  opacity: 0.85;
}

.loan div {
  color: #333;
  font-size: 0.95em;
}

.loan strong {
  color: #666;
  font-weight: 600;
}

button {
  margin-top: 10px;
  align-self: flex-start;
}

@media (max-width: 1024px) {
  .loan {
    flex: 1 1 calc(50% - 16px);
    max-width: calc(50% - 16px);
  }
}

@media (max-width: 640px) {
  .loan {
    flex: 1 1 100%;
    max-width: 100%;
  }
}
</style>