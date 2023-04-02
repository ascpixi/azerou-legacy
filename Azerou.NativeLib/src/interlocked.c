#include<stdint.h>
#include<intrin.h>

// Used by System.Threading.Interlocked.CompareExchange
int32_t Interlocked_CompareExchange32(volatile int32_t* location, int32_t value, int32_t comparand) {
	return _InterlockedCompareExchange(location, value, comparand);
}

int64_t Interlocked_CompareExchange64(volatile int64_t* location, int64_t value, int64_t comparand) {
	return _InterlockedCompareExchange64(location, value, comparand);
}

uint8_t Interlocked_CompareExchange128(volatile int64_t* location, int64_t valueHigh, int64_t valueLow, int64_t* comparandResult) {
	return _InterlockedCompareExchange128(location, valueHigh, valueLow, comparandResult);
}

// Used by System.Threading.Interlocked.Increment
int32_t Interlocked_Increment32(volatile int32_t* location) {
	return _InterlockedIncrement(location);
}

int64_t Interlocked_Increment64(volatile int64_t* location) {
	return _InterlockedIncrement64(location);
}

// Used by System.Threading.Interlocked.Decrement
int32_t Interlocked_Decrement32(volatile int32_t* location) {
	return _InterlockedDecrement(location);
}

int64_t Interlocked_Decrement64(volatile int64_t* location) {
	return _InterlockedDecrement64(location);
}

// Used by System.Threading.Interlocked.Exchange
int32_t Interlocked_Exchange32(volatile int32_t* location, int32_t value) {
	return _InterlockedExchange(location, value);
}

int64_t Interlocked_Exchange64(volatile int64_t* location, int64_t value) {
	return _InterlockedExchange64(location, value);
}

// Used by System.Threading.Interlocked.MemoryBarrier
void Interlocked_MemoryBarrier() {
	__faststorefence();
}

// Used by System.Threading.Interlocked.Add
int32_t Interlocked_Add32(volatile int32_t* dest, int32_t add) {
	return _InterlockedExchangeAdd(dest, add) + add;
}

int64_t Interlocked_Add64(volatile int64_t* dest, int64_t add) {
	return _InterlockedExchangeAdd64(dest, add) + add;
}

// Used by System.Interlocked.FetchAdd (specific to Azerou)
int32_t Interlocked_FetchAdd32(volatile int32_t* dest, int32_t add) {
	return _InterlockedExchangeAdd(dest, add);
}

int64_t Interlocked_FetchAdd64(volatile int64_t* dest, int64_t add) {
	return _InterlockedExchangeAdd64(dest, add);
}