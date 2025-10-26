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
  box-sizing: border-box;
  border-radius: 8px;
  padding: 16px;
  margin-bottom: 12px;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.05);
  transition: background-color 0.2s ease;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  color: #fff;
}

.loan.published {
  background-color: #5c7fa3; /* светло-синий */
  border: 1px solid #b3d7ff;
}

.loan.unpublished {
  background-color: #7a6a6a; /* светло-серый */
  border: 1px solid #ccc;
}

.loan div {
  margin-bottom: 6px;
}

button {
  padding: 6px 12px;
  background-color: #42b983;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  align-self: flex-start;
}

button:hover {
  background-color: #36966f;
}
</style>