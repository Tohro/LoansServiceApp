<template>
  <LoanFilters @applyFilters="applyFilters" :errors="filterErrors" />
  <div class="loan-grid">
    <LoanItem
        v-for="loan in sortedLoans"
        :key="loan.number"
        :loan="loan"
        @statusChanged="refresh"
    />
  </div>
</template>

<script setup>
import {ref, onMounted, computed} from 'vue'
import { getLoans, filterLoans } from '../api/loans'
import LoanItem from '../components/LoanItem.vue'
import LoanFilters from '../components/LoanFilters.vue'

const loans = ref([])

const sortedLoans = computed(() =>
    [...loans.value].sort((a, b) => a.status - b.status)
)

const fetchLoans = async () => {
  const res = await getLoans()
  if (res.data.success) loans.value = res.data.value
}

const filterErrors = ref({})

const applyFilters = async (filters) => {
  filterErrors.value = {}
  try {
    const res = await filterLoans(filters)
    if (res.data.success) {
      loans.value = res.data.value
    } else {
      filterErrors.value = res.data.errors || {}
    }
  } catch (e) {
    if (e.response?.status === 400 && e.response?.data?.errors) {
      filterErrors.value = e.response.data.errors
    }
  }
}

const refresh = () => fetchLoans()

onMounted(fetchLoans)
</script>
<style scoped>
h2 {
  margin-bottom: 16px;
  font-size: 1.5em;
  color: #333;
}

.loan-grid {
  display: flex;
  flex-wrap: wrap;
  gap: 16px;
  justify-content: normal;
}

.loan-grid::after {
  content: '';
  flex: 1 1 30%;
  max-width: 30%;
  visibility: hidden;
}
</style>