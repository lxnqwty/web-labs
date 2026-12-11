<script setup>
import { reactive } from 'vue'
import { auth } from '../auth.js'
import { categories, statusLabels } from '../ticketsStore.js'

defineProps({
  items: { type: Array, required: true },
  reviewers: { type: Array, default: () => [] },
})

const emit = defineEmits(['assign', 'change-status'])
const selectedReviewers = reactive({})

function categoryName(id) {
  return categories.find(category => category.id === Number(id))?.name ?? `Категория ${id}`
}
function selectedReviewer(item) {
  return selectedReviewers[item.id] ?? String(item.assigneeUserId ?? '')
}
function setReviewer(id, value) {
  selectedReviewers[id] = value
}
function assign(item) {
  const reviewerId = Number(selectedReviewer(item))
  if (Number.isInteger(reviewerId) && reviewerId > 0) emit('assign', { id: item.id, reviewerId })
}
function canProcess(item) {
  return auth.value?.user?.role === 'Reviewer' &&
    Number(item.assigneeUserId) === Number(auth.value?.user?.id)
}
</script>

<template>
  <div class="table-wrap">
    <table>
      <thead>
        <tr>
          <th>НОМЕР / ID</th><th>ТЕМА АКТИВНОСТИ</th><th>КАТЕГОРИЯ</th>
          <th>ИСПОЛНИТЕЛЬ</th><th>СТАТУС</th><th>ДЕЙСТВИЕ</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td class="number">#{{ item.number }}<small class="subline">id: {{ item.id }}</small></td>
          <td>
            <strong class="activity-name">{{ item.title }}</strong>
            <small class="subline">{{ item.description }}</small>
          </td>
          <td><span class="category">{{ categoryName(item.categoryId) }}</span></td>
          <td>
            <template v-if="auth?.user?.role === 'Manager'">
              <div v-if="reviewers.length" class="row-actions">
                <select class="row-select" :value="selectedReviewer(item)" aria-label="Исполнитель"
                  @change="setReviewer(item.id, $event.target.value)">
                  <option value="">Не назначен</option>
                  <option v-for="reviewer in reviewers" :key="reviewer.id" :value="reviewer.id">
                    {{ reviewer.fullName }}
                  </option>
                </select>
                <button class="small-action" type="button" :disabled="!reviewers.some(reviewer => Number(reviewer.id) === Number(selectedReviewer(item)))" @click="assign(item)">
                  Назначить
                </button>
              </div>
              <small v-if="item.assigneeUserId" class="subline assigned-label">
                Назначен: {{ reviewers.find(reviewer => Number(reviewer.id) === Number(item.assigneeUserId))?.fullName || 'Исполнитель' }}
              </small>
              <span v-else class="subline">Нет доступных исполнителей</span>
            </template>
            <span v-else class="subline">
              {{ item.assigneeUserId ? `ID пользователя ${item.assigneeUserId}` : 'Не назначен' }}
            </span>
          </td>
          <td>
            <span :class="['status', 'status-' + item.status.toLowerCase()]">
              <i></i>{{ statusLabels[item.status] }}
            </span>
          </td>
          <td>
            <div v-if="canProcess(item)" class="row-actions">
              <button v-if="item.status === 'New'" class="small-action" type="button"
                @click="emit('change-status', { id: item.id, status: 'InProgress' })">
                Взять в работу
              </button>
              <template v-else-if="item.status === 'InProgress'">
                <button class="small-action" type="button"
                  @click="emit('change-status', { id: item.id, status: 'Closed' })">Подтвердить</button>
                <button class="small-action secondary-action" type="button"
                  @click="emit('change-status', { id: item.id, status: 'Cancelled' })">Отклонить</button>
              </template>
              <span v-else class="subline">Действий нет</span>
            </div>
            <span v-else class="subline">—</span>
          </td>
        </tr>
        <tr v-if="items.length === 0"><td colspan="6" class="empty">Ничего не найдено. Измените запрос или фильтр.</td></tr>
      </tbody>
    </table>
  </div>
</template>
