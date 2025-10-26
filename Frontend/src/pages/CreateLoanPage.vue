<template>
  <div>
    <h2>Создать заявку</h2>
    <form @submit.prevent="submit">
      <div>
        <input v-model.number="amount" type="number" placeholder="Сумма" />
        <p v-if="errors.Amount" class="error">{{ errors.Amount[0] }}</p>
      </div>

      <div>
        <input v-model.number="termValue" type="number" placeholder="Срок" />
        <p v-if="errors.TermValue" class="error">{{ errors.TermValue[0] }}</p>
      </div>

      <div>
        <input v-model.number="interestValue" type="number" placeholder="Ставка" />
        <p v-if="errors.InterestValue" class="error">{{ errors.InterestValue[0] }}</p>
      </div>

      <button type="submit">Создать</button>
      <p v-if="generalError" class="error">{{ generalError }}</p>
    </form>

    <div v-if="createdLoan" class="created-loan">
      <h3>✅ Заявка создана:</h3>
      <p><strong>Номер:</strong> {{ createdLoan.number }}</p>
      <p><strong>Сумма:</strong> {{ createdLoan.amount }}</p>
      <p><strong>Срок:</strong> {{ createdLoan.termValue }} дней</p>
      <p><strong>Ставка:</strong> {{ createdLoan.interestValue }}%</p>
      <p><strong>Статус:</strong> {{ createdLoan.status === 0 ? 'Опубликована' : 'Снята' }}</p>
      <p><strong>Создана:</strong> {{ formatDate(createdLoan.createdAt) }}</p>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { createLoan } from '../api/loans'

const amount = ref(0)
const termValue = ref(0)
const interestValue = ref(0)

const generalError = ref('')
const errors = ref({})
const createdLoan = ref(null)

const formatDate = (dateStr) => new Date(dateStr).toLocaleString()

const submit = async () => {
  generalError.value = ''
  errors.value = {}
  createdLoan.value = null

  // 🔍 Локальная проверка
  const localErrors = {}
  if (amount.value <= 0) {
    localErrors.Amount = ['Сумма должна быть больше 0.']
  }
  if (termValue.value <= 0) {
    localErrors.TermValue = ['Срок должен быть больше 0.']
  }
  if (interestValue.value <= 0) {
    localErrors.InterestValue = ['Ставка должна быть больше 0.']
  }

  if (Object.keys(localErrors).length > 0) {
    errors.value = localErrors
    generalError.value = 'Пожалуйста, исправьте ошибки перед отправкой.'
    return
  }

  try {
    const res = await createLoan({
      amount: amount.value,
      termValue: termValue.value,
      interestValue: interestValue.value
    })
//проверка на сервере
    if (res.data?.success) {
      createdLoan.value = res.data.value
      amount.value = 0
      termValue.value = 0
      interestValue.value = 0
    } else {
      generalError.value = res.data?.errorMessage || 'Ошибка при создании заявки.'
    }
  } catch (e) {
    if (e.response?.status === 400 && e.response?.data?.errors) {
      errors.value = e.response.data.errors
      generalError.value = 'Проверьте корректность введённых данных.'
    } else {
      generalError.value = 'Ошибка при создании заявки.'
    }
    console.error(e)
  }
}
</script>

<style scoped>
form > div {
  margin-bottom: 12px;
}
.error {
  color: red;
  font-size: 0.9em;
  margin-top: 4px;
}
.created-loan {
  margin-top: 24px;
  padding: 16px;
  border: 1px solid #42b983;
  border-radius: 8px;
  background-color: #64a181;
}
.created-loan h3 {
  margin-bottom: 12px;
  color: #2c7a5f;
}
</style>