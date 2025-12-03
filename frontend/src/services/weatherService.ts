import api from './api'

export const weatherService = {
  async getWeatherByCity(cityId: number) {
    const res = await api.get(`/Weather/GetWeatherByCity?cityId=${cityId}`)
    return res.data
  },

  async compareCities(city1: number, city2: number) {
    const res = await api.get(`/Weather/CompareCities?cityId1=${city1}&cityId2=${city2}`)
    return res.data
  },

  async getForecast(city1: number) {
    const res = await api.get(`/Weather/GetForecast?cityId=${city1}`)
    return res.data
  },
}
