import { mockCreateTicket, mockGetTickets } from './mockTickets.js'
import { clearSession } from '../auth.js'

const USE_MOCK = import.meta.env.VITE_USE_MOCK === 'true'
const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

export class ApiError extends Error {
  constructor(message, status = null) {
    super(message)
    this.name = 'ApiError'
    this.status = status
  }
}

async function readResponse(response) {
  let data = {}
  try { data = await response.json() } catch {}
  if (!response.ok) {
    if (response.status === 401) clearSession()
    throw new ApiError(data.detail || data.title || data.message || `Ошибка HTTP: ${response.status}`, response.status)
  }
  return data
}

async function request(path, options = {}) {
  let response
  try {
    response = await fetch(`${baseUrl}${path}`, {
      ...options,
      credentials: 'include',
      headers: {
        ...(options.body ? { 'Content-Type': 'application/json' } : {}),
        ...options.headers,
      },
    })
  } catch {
    throw new ApiError('Нет ответа от сервера.')
  }
  return readResponse(response)
}

async function resolveMock(response) {
  if (!response.ok) throw new ApiError(response.data?.message || 'Запрос отклонён.', response.status)
  return response.data
}

export const login = credentials => request('/api/auth/login', {
  method: 'POST',
  body: JSON.stringify(credentials),
})

export const getCurrentUser = () => request('/api/auth/me')

export const logout = () => request('/api/auth/logout', { method: 'POST' })

export async function getTickets() {
  if (USE_MOCK) return resolveMock(await mockGetTickets())
  const data = await request('/api/tickets')
  return Array.isArray(data) ? data : data.items
}

export async function createTicket(body) {
  if (USE_MOCK) return resolveMock(await mockCreateTicket(body))
  return request('/api/tickets', { method: 'POST', body: JSON.stringify(body) })
}

export const getReviewers = () => request('/api/tickets/reviewers')

export const assignTicket = (id, assigneeUserId) =>
  request(`/api/tickets/${id}/assignee`, {
    method: 'PATCH',
    body: JSON.stringify({ assigneeUserId }),
  })

export const changeTicketStatus = (id, status) =>
  request(`/api/tickets/${id}/status`, {
    method: 'PATCH',
    body: JSON.stringify({ status }),
  })
