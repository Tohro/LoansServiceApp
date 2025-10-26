<template>
  <div class="filters">
    <div class="field">
      <select v-model="status">
        <option value="">Все</option>
        <option value="0">Опубликованные</option>
        <option value="1">Снятые</option>
      </select>
    </div>

    <div class="field">
      <input type="number" v-model.number="minAmount" placeholder="Мин. сумма" />
    </div>

    <div class="field">
      <input type="number" v-model.number="maxAmount" placeholder="Макс. сумма" />
    </div>

    <div class="field">
      <input type="number" v-model.number="minTerm" placeholder="Мин. срок" />
    </div>

    <div class="field">
      <input type="number" v-model.number="maxTerm" placeholder="Макс. срок" />
    </div>

    <ul v-if="allErrors.length" class="error-list">
      <li v-for="(msg, index) in allErrors" :key="index" class="error">{{ msg }}</li>
    </ul>
  </div>
</template>

<script setup>
import {ref, watch, computed} from 'vue'

const emit = defineEmits(['applyFilters'])
const props = defineProps({errors: Object})

const status = ref('')
const minAmount = ref('')
const maxAmount = ref('')
const minTerm = ref('')
const maxTerm = ref('')



const buildFilters = () => {
  const filters = {}
  if (status.value !== '') filters.status = Number(status.value)
  if (minAmount.value !== '') filters.minAmount = minAmount.value
  if (maxAmount.value !== '') filters.maxAmount = maxAmount.value
  if (minTerm.value !== '') filters.minTerm = minTerm.value
  if (maxTerm.value !== '') filters.maxTerm = maxTerm.value
  return filters
}

// Реактивная отправка
watch([status, minAmount, maxAmount, minTerm, maxTerm], () => {
  emit('applyFilters', buildFilters())
})

// Собираем все ошибки в один список
const allErrors = computed(() => {
  if (!props.errors) return []
  return Object.values(props.errors).flat()
})
</script>

<style scoped>
.filters {
  display: flex;
  flex-wrap: wrap;
  gap: 12px;
  margin-bottom: 20px;
}

.field {
  display: flex;
  flex-direction: column;
  min-width: 160px;
}

select,
input {
  padding: 6px;
  border-radius: 4px;
  border: 1px solid #ccc;
}

.error-list {
  margin-top: 12px;
  padding-left: 20px;
  color: red;
  font-size: 0.9em;
}

.error {
  margin-bottom: 4px;
}
</style>