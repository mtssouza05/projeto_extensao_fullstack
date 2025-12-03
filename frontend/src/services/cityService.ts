import api from './api'

export const cityService = {
  async listCities() {
    const res = await api.get('/City/ListCities')
    return res.data
  },
}
